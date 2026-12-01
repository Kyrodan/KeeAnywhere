# Prepares CHANGELOG.md for the website:
# - <include> (docs/_includes/changelog.md): all versions for the overview /changelog, each version
#   heading links to its own page
# - one page per version: docs/changelog/<version>.md -> /changelog/<version>/ with links to the
#   previous and next version (the KeeAnywhere plugin opens the page of the installed version)
# - sections "## x.y.z (unreleased)" only with --include-unreleased (staging)
# - links issue numbers (\#123) and GitHub user names (@name)
# Usage: python3 changelog-for-website.py CHANGELOG.md docs/_includes/changelog.md docs/changelog [--include-unreleased]
import os
import re
import sys

source, include, pages = sys.argv[1], sys.argv[2], sys.argv[3]
include_unreleased = '--include-unreleased' in sys.argv[4:]
repository = 'https://github.com/Kyrodan/KeeAnywhere'


def links(text):
    text = re.sub(r'\\#(\d+)', r'[#\1](' + repository + r'/issues/\1)', text)
    return re.sub(r'(?<![\w/`.@-])@([A-Za-z0-9](?:[A-Za-z0-9-]*[A-Za-z0-9])?)\b', r'[@\1](https://github.com/\1)', text)


def raw(text):
    # the changelog is processed by Liquid: '{{' or '{%' in it must not be interpreted
    return '{% raw %}\n' + text.strip() + '\n{% endraw %}\n'


text = open(source, encoding='utf-8').read().replace('\r\n', '\n')
versions = []
for section in re.split(r'(?m)^(?=## )', text):
    m = re.match(r'## (\S+) \(([^)]*)\)\n', section)
    if not m:
        continue
    if m.group(2) == 'unreleased' and not include_unreleased:
        continue
    versions.append({'version': m.group(1), 'date': m.group(2), 'body': links(section[m.end():])})

# overview: version headings link to the version pages
overview = ''
for v in versions:
    overview += '## [%s](/changelog/%s/) (%s)\n%s\n' % (v['version'], v['version'], v['date'], v['body'])
with open(include, 'w', encoding='utf-8') as f:
    f.write(raw(overview))

os.makedirs(pages, exist_ok=True)
for i, v in enumerate(versions):
    newer = versions[i - 1]['version'] if i > 0 else None
    older = versions[i + 1]['version'] if i + 1 < len(versions) else None
    released = v['date'] != 'unreleased'
    nav = '<nav class="version-nav" aria-label="Versions">'
    nav += '<a href="/changelog/%s/">&larr; %s</a>' % (older, older) if older else '<span></span>'
    nav += '<a href="/changelog/">All versions</a>'
    nav += '<a href="/changelog/%s/">%s &rarr;</a>' % (newer, newer) if newer else '<span></span>'
    nav += '</nav>'
    page = '---\n'
    page += 'title: KeeAnywhere %s\n' % v['version']
    page += 'description: %s\n' % ('Released on ' + v['date'] if released else 'Not released yet')
    page += 'permalink: /changelog/%s/\n' % v['version']
    page += '---\n'
    page += '<div class="changelog" markdown="1">\n' + raw(v['body']) + '</div>\n\n' + nav + '\n'
    if released:
        page += ('\n<p class="page-meta">This version on <a class="external" target="_blank" rel="noopener noreferrer" '
                 'href="%s/releases/tag/v%s">GitHub Releases</a>, with its files.</p>\n' % (repository, v['version']))
    with open(os.path.join(pages, v['version'] + '.md'), 'w', encoding='utf-8') as f:
        f.write(page)

print('%d versions' % len(versions))
