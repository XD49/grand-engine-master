r"""Shared helper for the Tripo scripts: loads the API key at runtime from the Windows User environment
(HKCU\Environment, set by the director) without printing it, and returns a TripoClient. Never log the key."""
import os, winreg
from tripo3d import TripoClient


def _key():
    k = os.environ.get("TRIPO_API_KEY")
    if not k:
        with winreg.OpenKey(winreg.HKEY_CURRENT_USER, "Environment") as h:
            k = winreg.QueryValueEx(h, "TRIPO_API_KEY")[0]
    if not k:
        raise SystemExit("TRIPO_API_KEY is not set in the User environment")
    return k


def client():
    return TripoClient(api_key=_key())
