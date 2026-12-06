#!/usr/bin/env python3
"""Outil UGS de tenGO (sans dépendance) : classements du défi du jour.

Auth : clé du compte de service « Claude tenGO » (rôles sur le seul projet Ten Go), rangée dans config/ugs.env
(ignoré par git, JAMAIS committée) :
    source config/ugs.env && python3 Tools/ugs/ugs.py <commande> [args]

Commandes :
    envs                      projet et environnement utilisés
    leaderboards              crée / met à jour les classements décrits par Assets/Leaderboards/*.lb
                              (une première remise à zéro passée est recalculée : DailyRanking.FirstReset)
    list                      classements existants et leur prochaine remise à zéro
    scores <leaderboardId>    affiche les meilleurs scores d'un classement
    reset <leaderboardId>     efface les scores de la version courante

Projet : UGS_PROJECT ou cloudProjectId de ProjectSettings ; environnement : UGS_ENV (production par défaut).
Noms de classement en ASCII sans ponctuation : Leaderboards refuse « : » et les accents.
"""
import base64
import datetime as dt
import glob
import json
import os
import re
import sys
import urllib.error
import urllib.request

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
API = "https://services.api.unity.com"


def project_id():
    pid = os.environ.get("UGS_PROJECT")
    if pid:
        return pid
    with open(os.path.join(ROOT, "ProjectSettings", "ProjectSettings.asset"), encoding="utf-8") as f:
        m = re.search(r"^  cloudProjectId: *(\S+)", f.read(), re.M)
    if not m:
        sys.exit("cloudProjectId vide dans ProjectSettings.asset et UGS_PROJECT absent.")
    return m.group(1)


def basic():
    kid, secret = os.environ.get("UGS_KEY_ID"), os.environ.get("UGS_SECRET")
    if not kid or not secret:
        sys.exit("UGS_KEY_ID / UGS_SECRET manquants : source config/ugs.env")
    return "Basic " + base64.b64encode(f"{kid}:{secret}".encode()).decode()


def http(method, url, body=None):
    data = None if body is None else json.dumps(body).encode()
    req = urllib.request.Request(url, data=data, method=method)
    req.add_header("Content-Type", "application/json")
    req.add_header("Authorization", basic())
    try:
        with urllib.request.urlopen(req) as r:
            raw = r.read()
            return r.status, (json.loads(raw) if raw else None)
    except urllib.error.HTTPError as e:
        raw = e.read()
        try:
            return e.code, json.loads(raw)
        except Exception:
            return e.code, raw.decode(errors="replace")


def env_id(pid):
    name = os.environ.get("UGS_ENV", "production")
    code, d = http("GET", f"{API}/unity/v1/projects/{pid}/environments")
    for e in (d or {}).get("results", []):
        if e["name"] == name:
            return e["id"]
    sys.exit(f"environnement {name} introuvable : {code} {d}")


def first_reset(slot, after):
    """Miroir de DailyRanking.FirstReset : 0 h UTC, J+3 d'un jour de l'emplacement."""
    epoch = dt.date(1970, 1, 1)
    day = after.date() + dt.timedelta(days=1)
    while ((day - epoch).days - 3 - slot) % 7:
        day += dt.timedelta(days=1)
    return day.strftime("%Y-%m-%dT00:00:00Z")


def load_boards():
    boards = []
    now = dt.datetime.now(dt.timezone.utc)
    for path in sorted(glob.glob(os.path.join(ROOT, "Assets", "Leaderboards", "*.lb"))):
        with open(path, encoding="utf-8") as f:
            cfg = json.load(f)
        lid = os.path.splitext(os.path.basename(path))[0]
        body = {"id": lid, "name": cfg["Name"], "sortOrder": cfg["SortOrder"], "updateType": cfg["UpdateType"]}
        rc = cfg.get("ResetConfig")
        if rc:
            start = rc["Start"]
            if dt.datetime.strptime(start, "%Y-%m-%dT%H:%M:%SZ").replace(tzinfo=dt.timezone.utc) <= now + dt.timedelta(minutes=5):
                start = first_reset(int(lid.rsplit("_", 1)[1]), now)
            body["resetConfig"] = {"start": start, "schedule": rc["Schedule"], "archive": bool(rc.get("Archive", False))}
        boards.append(body)
    return boards


def cmd_leaderboards(pid, eid):
    base = f"{API}/leaderboards/v1/projects/{pid}/environments/{eid}/leaderboards"
    for body in load_boards():
        lid = body["id"]
        code, d = http("POST", base, body)
        if code == 409:
            upd = {k: v for k, v in body.items() if k not in ("id", "resetConfig")}
            code, d = http("PATCH", f"{base}/{lid}", upd)
            print(f"• {lid} mis à jour ({code})" if code in (200, 204) else f"✗ {lid} : {code} {d}")
        else:
            reset = body.get("resetConfig", {}).get("start", "-")
            print(f"✓ {lid} créé (1re remise à zéro {reset})" if code in (200, 201) else f"✗ {lid} : {code} {d}")


def cmd_list(pid, eid):
    code, d = http("GET", f"{API}/leaderboards/v1/projects/{pid}/environments/{eid}/leaderboards?limit=50")
    if code != 200:
        sys.exit(f"{code} {d}")
    for b in d.get("results", []):
        rc = b.get("resetConfig") or {}
        print(f"{b['id']:10} {b.get('name',''):18} {b.get('sortOrder')} {b.get('updateType')} "
              f"start={rc.get('start','-')} schedule={rc.get('schedule','-')} archive={rc.get('archive','-')}")


def cmd_scores(pid, eid, lid):
    code, d = http("GET", f"{API}/leaderboards/v1/projects/{pid}/environments/{eid}/leaderboards/{lid}/scores?limit=20")
    if code != 200:
        sys.exit(f"{code} {d}")
    print(f"{d.get('total', 0)} joueur(s)")
    for e in d.get("results", []):
        print(f"{e['rank'] + 1:>4}  {e['score']:>8.0f}  {e.get('playerName', '')}")


def cmd_reset(pid, eid, lid):
    code, d = http("DELETE", f"{API}/leaderboards/v1/projects/{pid}/environments/{eid}/leaderboards/{lid}/scores")
    print("scores effacés" if code in (200, 204) else f"✗ {code} {d}")


def main():
    if len(sys.argv) < 2 or sys.argv[1] not in ("envs", "leaderboards", "list", "scores", "reset"):
        print(__doc__)
        sys.exit(2)
    cmd = sys.argv[1]
    pid = project_id()
    eid = env_id(pid)
    if cmd == "envs":
        print(f"projet {pid}, environnement {os.environ.get('UGS_ENV', 'production')} = {eid}")
    elif cmd == "leaderboards":
        cmd_leaderboards(pid, eid)
    elif cmd == "list":
        cmd_list(pid, eid)
    elif cmd in ("scores", "reset"):
        if len(sys.argv) < 3:
            sys.exit(f"usage : {cmd} <leaderboardId>")
        (cmd_scores if cmd == "scores" else cmd_reset)(pid, eid, sys.argv[2])


if __name__ == "__main__":
    main()
