# Prepares CHANGELOG.md for the website:
# - <target> (docs/_includes/changelog.md, page /changelog): all versions, without sections
#   "## x.y.z (unreleased)" - unless --include-unreleased (staging)
# - <target>-latest (docs/_includes/changelog-latest.md, page /whats-new): only the newest
#   released version - the "What's new" link belongs to the latest release
# - links issue numbers (\#123) and GitHub user names (@name)
# Usage: python3 changelog-for-website.py CHANGELOG.md docs/_includes/changelog.md [--include-unreleased]
import re
import sys

source, target = sys.argv[1], sys.argv[2]
include_unreleased = '--include-unreleased' in sys.argv[3:]
repository = 'https://github.com/Kyrodan/KeeAnywhere'


def links(text):
    text = re.sub(r'\\#(\d+)', r'[#\1](' + repository + r'/issues/\1)', text)
    return re.sub(r'(?<![\w/`.@-])@([A-Za-z0-9](?:[A-Za-z0-9-]*[A-Za-z0-9])?)\b', r'[@\1](https://github.com/\1)', text)


def write(path, text):
    # raw: the changelog is included by Liquid, '{{' in it must not be interpreted
    with open(path, 'w', encoding='utf-8') as f:
        f.write('{% raw %}\n' + links(text).strip() + '\n{% endraw %}\n')


text = open(source, encoding='utf-8').read().replace('\r\n', '\n')
sections = [s for s in re.split(r'(?m)^(?=## )', text) if s.startswith('## ')]
released = [s for s in sections if not re.match(r'## .*\(unreleased\)', s)]

write(target, ''.join(sections if include_unreleased else released))
write(re.sub(r'\.md$', '', target) + '-latest.md', released[0] if released else '')
