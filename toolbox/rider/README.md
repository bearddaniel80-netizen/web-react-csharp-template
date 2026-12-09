# rider

[Back to main](../../README.md)

## Description
JetBrains Rider is a cross-platform integrated development environment (IDE) best known for .NET development, though it also supports web technologies such as JavaScript, TypeScript, and React, along with SQL and other languages through built-in tooling and plugins. It bundles a code editor, a powerful debugger, a test runner, database tools, and project management into one workspace, with deep refactoring, code analysis, and NuGet and MSBuild integration. Developers choose it for its speed, its depth of language intelligence, and its reliability on large C# solutions across Windows, macOS, and Linux. It is free for non-commercial use and licensed for commercial work, and it remains a polished, full-featured alternative to Visual Studio for professional .NET projects.
---

## How to run

Compatiable with `bash` or `zsh`.

```bash
bash ./install.sh -rider
```

```zsh
zsh ./install.sh -rider
```

[Dashboard](http://localhost:6080/vnc.html)

---

## Notes
Memory: Rider is heavy. Give Docker at least 4 GB of RAM, and keep --shm-size=1g or the UI can crash.
Persistence: mount /home/developer/.config/JetBrains and .local/share/JetBrains if you want settings and caches to survive restarts.
Licensing: Rider is free for non-commercial use but needs a sign-in or license on first launch. For client work you'd need a paid license.
Auth: -nopw is fine on localhost. If you put this behind your Caddy proxy, add auth there, since anyone who reaches port 6080 gets a full desktop.
Missing libs: on first run, if Rider complains about a missing .so, install the matching Fedora package. The list above covers the common ones.
Version URL: if the download 404s, the version string or the -aarch64 suffix is the usual cause. Check the filename on JetBrains' download page.
