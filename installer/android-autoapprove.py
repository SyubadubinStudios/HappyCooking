"""Taps through the device's install-confirmation dialogs while `adb install` runs.

Some vendors (Huawei/EMUI, Xiaomi/MIUI, OPPO/ColorOS) show extra "install from USB?"
prompts that block `adb install`. This helper polls the UI hierarchy with uiautomator
and taps the approval buttons until the install log reports a result.

Usage: python installer/android-autoapprove.py <apk> [--adb <path>] [--timeout 120]
"""
import argparse
import os
import re
import subprocess
import sys
import time
import xml.etree.ElementTree as ET

APPROVE = {
    "lanjutkan", "instal", "install", "pasang", "izinkan", "allow", "ok", "continue",
    "tetap pasang", "install anyway", "lanjut", "selesai", "done",
    "saya memahami risikonya", "i understand the risks",
}
INSTALLERS = ("packageinstaller", "permissioncontroller", "securitycenter", "safecenter", "systemmanager",
              "huawei.appmarket")
# Store screens list "you may also like" apps with their own install buttons: never tap those.
BLOCKED_IDS = ("downbtn", "hwprogressbutton", "hw_appmarket_install", "recommend")


def default_adb() -> str:
    sdk = os.environ.get("ANDROID_HOME") or os.path.join(os.environ.get("LOCALAPPDATA", ""), "Android", "Sdk")
    path = os.path.join(sdk, "platform-tools", "adb.exe" if os.name == "nt" else "adb")
    return path if os.path.exists(path) else "adb"


def ui_dump(adb: str) -> str:
    subprocess.run([adb, "shell", "uiautomator", "dump", "/sdcard/hc_ui.xml"], capture_output=True, timeout=20)
    return subprocess.run([adb, "exec-out", "cat", "/sdcard/hc_ui.xml"], capture_output=True, timeout=20).stdout.decode("utf-8", "replace")


def find_button(xml: str):
    try:
        root = ET.fromstring(xml)
    except ET.ParseError:
        return None
    for node in root.iter("node"):
        pkg = node.get("package", "")
        if not any(p in pkg for p in INSTALLERS):
            continue
        if any(b in node.get("resource-id", "") for b in BLOCKED_IDS):
            continue
        # Huawei puts a "I understand the risks" checkbox before the install button.
        text = node.get("text", "").strip().lower()
        clickable = node.get("clickable") == "true" or node.get("checkable") == "true"
        if text in APPROVE and clickable and node.get("enabled") == "true":
            if node.get("checkable") == "true" and node.get("checked") == "true":
                continue
            m = re.findall(r"\d+", node.get("bounds", ""))
            if len(m) == 4:
                x1, y1, x2, y2 = map(int, m)
                return text, (x1 + x2) // 2, (y1 + y2) // 2
    return None


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("apk")
    ap.add_argument("--adb", default=default_adb())
    ap.add_argument("--timeout", type=int, default=180)
    a = ap.parse_args()

    proc = subprocess.Popen([a.adb, "install", "-r", a.apk], stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
    deadline = time.time() + a.timeout
    while proc.poll() is None and time.time() < deadline:
        hit = find_button(ui_dump(a.adb))
        if hit:
            label, x, y = hit
            print(f"tap '{label}' at {x},{y}", flush=True)
            subprocess.run([a.adb, "shell", "input", "tap", str(x), str(y)], timeout=10)
            time.sleep(1.0)
        else:
            time.sleep(1.5)
    if proc.poll() is None:
        proc.kill()
        print("install timed out", file=sys.stderr)
        return 1
    out = proc.stdout.read().decode("utf-8", "replace")
    print(out.strip())
    return 0 if "Success" in out else 1


if __name__ == "__main__":
    sys.exit(main())
