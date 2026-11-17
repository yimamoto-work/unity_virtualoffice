# 10. ツール解説：役割と操作を区別する

## 最初の説明（1分）

Unityは3D空間を作り動かす環境、VS Codeはソースコード編集、GitHub CopilotはAIによる変更提案、Gitは履歴保存、GitHubはチーム共有の場所。**Copilotの返答は実行確認ではなく、Unity Editorで実際に検証が必要**。

| ツール | 役割 | この教材でやること | やらないこと |
| --- | --- | --- | --- |
| Unity Hub | Editorのインストール、ライセンス認証、プロジェクト一覧 | 対応Unityパッチを選んで起動 | C#コードの作成 |
| Unity Editor | 3Dシーン・Material編集、Play、Console | オフィス生成・目視・実行確認 | 生成AIの会話主体 |
| VS Code | C#編集、差分表示、Git操作 | `OfficeSceneBuilder.cs` の編集 | UnityのScene実行そのもの |
| GitHub Copilot | コード理解、変更案・実装支援 | 机追加コードを提案/編集 | Editor動作を自動で保証すること |
| Git | バージョン管理、ロールバックの手がかり | 正常状態をコミット | ライセンス管理 |
| GitHub | 非公開リポジトリ、教材配布 | Clone、PR、履歴参照 | Unity Editorの置き換え |
| DDEV | PHP/Node等のWeb環境をコンテナ管理 | 次回Drupal API連携では検討 | Unity Editorそのものの代替 |

## Unity Hub

- Unity Editorの複数バージョンを管理。チームは**パッチバージョンまで統一**。
- `Add project from disk` から、clone済みのUnityプロジェクトを追加する。
- Unity Hub自体はUnity Editorではない。Editorの利用ライセンスが別途必要。

## Unity Editor

- 主な作業は Hierarchy / Scene / Game / Inspector / Project / Console の6ウィンドウ。
- 上部Playボタンで起動/停止。
- Consoleの**赤がError**。ログや警告がゼロでなくてもよいが、赤エラーは解消。
- `Tools > Virtual Office > Build Starter Office` は教材固有のメニュー。Unity標準メニューではない。

## VS Code

- プロジェクトの**ルートフォルダー**を開く。
- MicrosoftのUnity拡張、C#、C# Dev Kitを利用。UnityのPackage Managerでは `Visual Studio Editor` 2.0.20+ を確認。
- コード編集後、保存しUnityに戻ってコンパイル完了を確認。

## GitHub Copilot

- `.github/copilot-instructions.md` にプロジェクト制約がある（パッケージ追加禁止、上書き注意など）。
- 初回の指示は「コードを読んで説明・変更しない」。2回目から小さく変更。
- **Plan/Ask的な説明 → コード編集 → diffレビュー → 手動動作確認**を分ける。UIのモード名称はCopilotのバージョンにより異なる。
- AIの提案をそのまま適用せず、変更ファイルとUnityのConsoleを確認。
- 機密情報、会社の認証情報、顧客コード、APIキーを入力しない。

## Git/GitHub

- Gitのコミットは**動作する状態**で作成。変更を細分化し、差分が読めるようにする。
- `Assets/**/.meta` は重要。`Library/` などの生成キャッシュは無視する。
- 同じ `.unity` ファイルの同時編集は競合しやすい。個人シーン＋ブランチを使う。
- GitHubにプッシュする場合は、組織承認済みの**Private**リポジトリにする。

## DDEV

- 今回の3D制作には原則不要。Unity EditorはローカルのGUI環境で起動する。
- 次回Drupal JSON:APIを叩いて社員掲示板を表示するなど、Web API連携に発展するときに役立つ。

## 実際の流れを1行で

`Unity Hubで開く → Editorで配置を見る → VS Code/CopilotでC#編集 → Unityで再生成・Play → Gitコミット → 必要ならGitHubで共有`

公式：
- https://code.visualstudio.com/docs/other/unity
- https://marketplace.visualstudio.com/items?itemName=VisualStudioToolsForUnity.vstuc
- https://docs.github.com/en/copilot/how-tos/copilot-in-your-ide/customize-copilot/configure-custom-instructions/add-repository-instructions-in-your-ide
