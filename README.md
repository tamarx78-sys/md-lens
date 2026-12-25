# MD Lens 2.2

[日本語](README.ja.md)

MD Lens is a Windows viewer for local Markdown. It opens documents in a dedicated Google Chrome window with tabs, a heading outline, zoom, source view, and a copy button for code blocks. Use Chrome’s built-in translation to read a document in your preferred language. The viewer controls and the setup tool are in Japanese.

## Quick start

1. Install Google Chrome on Windows 11. Download [`MDLens-2.2-Windows.zip`](https://github.com/tamarx78-sys/md-lens/releases/download/v2.2/MDLens-2.2-Windows.zip) and extract all files to a folder you plan to keep.
2. Launch `MDLens.exe`. Select **開く** (Open), press Ctrl+O, or drop Markdown files onto the viewer. You can also drop files onto the executable.
3. To translate, right-click the document and choose Chrome’s translation command. Choose the target language in Chrome.

Use the tabs to switch documents and the top-left button to open the outline. Press Ctrl+F to search or Esc to close the outline. Click the zoom percentage to reset it to 100%. The **〈/〉** button shows the original Markdown, and **コピー** (Copy) copies the original code from a code block.

## Screenshot

![MD Lens 2.2 displaying a shortcut table and a PowerShell code block](docs/images/md-lens-2.2.png)

Try the [sample Markdown](examples/md-lens-sample.md) shown here.

## Open Markdown files by double-clicking

1. Keep `MDLens.exe`, `MDLensSetup.exe`, and `MDLens-Document.ico` together.
2. Run `MDLensSetup.exe` and choose **はい** (Yes). In Windows **Default apps**, search for **MD Lens** and assign it to `.md`.
3. Before moving or deleting the folder, choose a different default app for `.md`. Run `MDLensSetup.exe` from the original folder and choose **いいえ** (No) to unregister. After a move, register again from the new folder.

## Translation and file handling

- Chrome controls translation availability and language selection. Translation may send document content to Google. Translate confidential documents only if you have permission. Check commands, paths, and options against the original before running them.
- Translation changes the displayed page. Switching tabs or toggling source view may require translating again.
- The launcher serves the initial documents through a temporary address on `127.0.0.1`. Keep the address private. If the viewer cannot reload after sleep, reopen the app. Reloading drops tabs added after launch.
- Use UTF-8 files with `.md`, `.markdown`, `.mdx`, or `.txt` extensions. Raw HTML appears as text and images appear as alternative text. Relative document links and JSX execution are unsupported.

## Build from source

Run the following command in Windows PowerShell from the source folder.

```powershell
.\build.ps1
```

The script uses the C# compiler included with .NET Framework 4.x to build `MDLens.exe` and `MDLensSetup.exe` and assemble the Windows distribution files in `dist\`. The viewer embeds Marked 17.0.5, the page, and the app icon resources. The setup tool embeds the document icon and uses the neighboring `MDLens-Document.ico` for the Windows file association.

## License

The MD Lens code and icons are available under the [MIT License](LICENSE). The bundled Marked 17.0.5 license and its Markdown notice are in [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
