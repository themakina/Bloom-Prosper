"""Lokale WebKitGTK-Prüfung mit isolierten Profilen und virtueller Anzeige."""
import os
import subprocess
import sys
import tempfile
from pathlib import Path

here = Path(__file__).resolve().parent
output = Path(os.environ.get("QA_OUTPUT", here.parents[1] / "testbilder" / "webkitgtk")).resolve()
output.mkdir(exist_ok=True, parents=True)
if not __debug__:
    raise RuntimeError("Die Tests benötigen Python ohne -O.")

with tempfile.TemporaryDirectory(dir=output) as work:
    for stage in ("garden", "restart", "files", "layout"):
        # Ausschließlich Neustart und erster Durchlauf teilen dasselbe Profil.
        profile = Path(work) / ("garden" if stage == "restart" else stage)
        profile.mkdir(mode=0o700, exist_ok=True)
        env = dict(os.environ, XDG_RUNTIME_DIR=str(profile), TMPDIR=str(profile),
                   XDG_DATA_HOME=str(profile), XDG_CONFIG_HOME=str(profile),
                   XDG_CACHE_HOME=str(profile), XDG_STATE_HOME=str(profile),
                   NO_AT_BRIDGE="1", WEBKIT_DISABLE_COMPOSITING_MODE="1")
        print("WebKitGTK ·", stage, flush=True)
        subprocess.run([sys.executable, "-B", "-u", str(here / "scenario.py"), stage],
                       cwd=output, env=env, check=True, timeout=160)

print("WebKitGTK erfolgreich, Kontrollbilder in", output)
