# /// script
# requires-python = ">=3.12"
# dependencies = ["mcp==1.26.0"]
# ///
"""Read an exact-version AtomUI AgentDocs bundle through the CLI or MCP."""

import argparse
from hashlib import sha256
import json
from pathlib import Path
import sys


def query(docs: Path, version: str, control: str, member: str) -> dict:
    manifest = json.loads((docs / "manifest.json").read_bytes())
    if manifest["schemaVersion"] != 1 or manifest["product"] != "AtomUI":
        raise ValueError("This sample expects an AtomUI AgentDocs schema v1 manifest.")
    actual = manifest["version"]
    if actual != version:
        raise ValueError(f"Requested AtomUI {version}; AgentDocs bundle version is {actual}.")

    data = (docs / "bundle.json").read_bytes()
    if sha256(data).hexdigest() != manifest["bundle"]["sha256"]:
        raise ValueError("bundle.json SHA-256 does not match manifest.json.")
    bundle = json.loads(data)
    if bundle["schemaVersion"] != 1 or bundle["provenance"]["version"] != actual:
        raise ValueError("Bundle schema or provenance does not match the version manifest.")

    matches = [
        item for item in bundle["components"]
        if control in (item["name"], item["id"])
    ]
    if len(matches) != 1:
        raise ValueError(f"Expected one component for {control!r}; found {len(matches)}.")
    component = matches[0]
    property_info = next(
        (item for item in component["properties"] if item["name"] == member), None
    )
    if property_info is None:
        raise ValueError(f"{component['name']} has no documented property {member!r}.")
    assembly = next(item for item in bundle["assemblies"] if item["name"] == component["assembly"])

    return {
        "version": actual,
        "control": component["id"],
        "package": assembly["packageId"],
        "namespace": component["namespace"],
        "property": {
            name: property_info[name]
            for name in ("name", "type", "access", "declaredBy")
        },
    }


def serve(docs: Path) -> None:
    from mcp.server.fastmcp import FastMCP

    server = FastMCP("AtomUI manual sample")

    @server.tool()
    def read_control(version: str, control: str, member: str) -> dict:
        """Read one public property from an exact-version AtomUI AgentDocs bundle."""
        return query(docs, version, control, member)

    server.run(transport="stdio")


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--docs", type=Path, required=True, help="Directory with manifest.json and bundle.json.")
    commands = parser.add_subparsers(dest="command", required=True)
    info = commands.add_parser("info", help="Read a public control property.")
    info.add_argument("control")
    info.add_argument("member")
    info.add_argument("--version", required=True)
    commands.add_parser("serve", help="Start the read-only stdio MCP server.")
    args = parser.parse_args()

    if args.command == "serve":
        serve(args.docs)
        return 0
    try:
        result = query(args.docs, args.version, args.control, args.member)
    except (ValueError, OSError, KeyError) as error:
        print(error, file=sys.stderr)
        return 1
    print(json.dumps(result, ensure_ascii=False, indent=2))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
