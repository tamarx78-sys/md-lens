# MD Lens 2.2

[English](README.md)

MD Lens は Windows でローカルの Markdown を読むためのビューアーです。Google Chrome の専用ウィンドウで、タブ、見出しの目次、表示倍率の調整、原文表示、コードのコピーを使えます。英語の README や技術資料は、必要に応じて Chrome の組み込み翻訳で読めます。操作画面と関連付けツールは日本語です。

## 使い方

1. Windows 11 に Google Chrome をインストールします。[`MDLens-2.2-Windows.zip`](https://github.com/tamarx78-sys/md-lens/releases/download/v2.2/MDLens-2.2-Windows.zip) をダウンロードし、使い続けるフォルダーにすべて展開します。
2. `MDLens.exe` を起動し、**開く**、Ctrl+O、またはウィンドウへのドラッグ＆ドロップで Markdown を読み込みます。ファイルを直接 EXE にドロップして起動することもできます。
3. 翻訳するには、本文を右クリックして Chrome の翻訳を選びます。翻訳先の言語は Chrome 側で選べます。

タブで文書を切り替え、左上のボタンで目次を開きます。Ctrl+F で検索し、Esc で目次を閉じられます。倍率の数字を押すと 100% に戻ります。**〈/〉** で原文の Markdown を表示し、コード欄の **コピー** で翻訳前のコードをコピーできます。

## スクリーンショット

![ショートカットの表と PowerShell のコード例を表示した MD Lens 2.2](docs/images/md-lens-2.2.png)

画像で使用した文書は [サンプル Markdown](examples/md-lens-sample.md) から取得できます。

## ダブルクリックで開くには

1. `MDLens.exe`、`MDLensSetup.exe`、`MDLens-Document.ico` を同じフォルダーに置きます。
2. `MDLensSetup.exe` を起動して **はい** を選び、Windows の **既定のアプリ** で **MD Lens** を検索して `.md` に指定します。
3. フォルダーを移動または削除する前に、`.md` の既定を別のアプリに変更します。元のフォルダーで `MDLensSetup.exe` を実行し、**いいえ** を選んで登録を解除します。移動後は新しい場所で再登録します。

## 翻訳とファイルの取り扱い

- 翻訳の利用可否や言語は Chrome の設定と環境に依存します。翻訳時に文書の内容が Google に送信される場合があります。機密文書は許可を得たうえで翻訳してください。コマンド、パス、オプションは実行前に原文と照合してください。
- 翻訳は画面表示に反映されます。タブや原文表示を切り替えた後は、再翻訳が必要な場合があります。
- 起動時に渡した文書は `127.0.0.1` の一時アドレスで表示します。アドレスは共有しないでください。スリープの後などに再読み込みできない場合はアプリを開き直してください。再読み込みすると起動後に追加したタブは失われます。
- UTF-8 の `.md`、`.markdown`、`.mdx`、`.txt` に対応します。埋め込み HTML は文字で、画像は代替テキストで表示します。相対パスのリンクと JSX の実行には対応していません。

## ソースからビルド

ソースフォルダーで Windows PowerShell から実行します。

```powershell
.\build.ps1
```

.NET Framework 4.x 付属の C# コンパイラで `MDLens.exe` と `MDLensSetup.exe` をビルドし、`dist\` に Windows 配布用ファイルをまとめます。本体には Marked 17.0.5、ビューアー画面、アプリアイコンを埋め込みます。関連付けツールには書類アイコンを埋め込み、Windows への登録には同じフォルダーにある `MDLens-Document.ico` を使います。

## ライセンス

MD Lens のコードとアイコンには [MIT ライセンス](LICENSE) が適用されます。同梱する Marked 17.0.5 のライセンスと、Marked に含まれる Markdown の著作権表示は [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) を参照してください。
