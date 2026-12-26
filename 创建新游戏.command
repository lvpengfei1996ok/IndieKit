#!/bin/bash
set -e
cd "$(dirname "$0")"
read -r -p "英文项目代号（例如 CloudPost）  " code
read -r -p "游戏显示名（例如 云上邮局）  " title
python3 create.py --git --check -- "$code" "$title"
echo "已通过验证。进入新目录双击「试玩游戏.command」。"
