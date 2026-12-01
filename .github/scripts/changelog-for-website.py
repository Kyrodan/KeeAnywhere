# Prepares CHANGELOG.md for the website (docs/changelog.md includes the result):
# - drops sections "## x.y.z (unreleased)" - unless --include-unreleased (staging)
# - links issue numbers (\#123) and GitHub user names (@name)
# Usage: python3 changelog-for-website.py CHANGELOG.md docs/_includes/changelog.md [--include-unreleased]
import re
import sys

source, target = sys.argv[1], sys.argv[2]
include_unreleased = '--include-unreleased' in sys.argv[3:]
repository = 'https://github.com/Kyrodan/KeeAnywhere'

text = open(source, encoding='utf-8').read().replace('\r\n', '\n')

sections = re.split(r'(?m)^(?=## )', text)
if not include_unreleased:
    sections = [s for s in sections if not re.match(r'## .*\(unreleased\)', s)]
text = ''.join(sections)

text = re.sub(r'\\#(\d+)', r'[#\1](' + repository + r'/issues/\1)', text)
text = re.sub(r'(?<![\w/`.@-])@([A-Za-z0-9](?:[A-Za-z0-9-]*[A-Za-z0-9])?)\b', r'[@\1](https://github.com/\1)', text)

# raw: the changelog is included by Liquid, '{{' in it must not be interpreted
with open(target, 'w', encoding='utf-8') as f:
    f.write('{% raw %}\n' + text.strip() + '\n{% endraw %}\n')
