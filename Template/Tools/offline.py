import os, pathlib, xml.etree.ElementTree as ET
root = ET.Element("configuration")
sources = ET.SubElement(root,"packageSources")
ET.SubElement(sources,"clear")
for name in ("RestoreSources","INDIE_FEED"):
    if os.getenv(name):
        ET.SubElement(sources,"add",key=name,value=os.environ[name])
ET.ElementTree(root).write(".work/cli/.nuget/NuGet/NuGet.Config",encoding="utf-8")
