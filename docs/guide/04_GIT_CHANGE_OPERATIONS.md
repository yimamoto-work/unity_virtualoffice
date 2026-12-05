# 04｜Git・変更管理・トラブル対応

## 1. 基本ルール

- `main`：安定版の基準。変更作業は`feature/<topic>`または`workshop/<id>/<topic>`で行う。
- Unity用`.gitignore`を維持し、`Library/`、`Temp/`、`Logs/`、`Obj/`、`Builds/`、`UserSettings/`等を除外。
- `Assets/**/*`と**対応`.meta`**、`Packages/manifest.json` / `packages-lock.json`、共有`ProjectSettings/`、`README` / `docs`を適切に管理。
- `.unity`と`.prefab`はUnity YAMLによる競合が起きやすい。複数人で同じScene/Prefabを同時改修しない。
- Scene・Materialの変更は見た目だけでなく**認証・通信・FPS・コライダーへの副作用**も確認。

## 2. 開発の流れ

```text
Issue（目的・対象・受入条件）
 → feature/ または workshop/ ブランチ
 → Copilotで理解・小さな変更
 → diffレビュー
 → Unityコンパイル/Play
 → 必要に応じてWindowsビルド/2クライアント
 → PR→レビュー→mainへ統合
 → GitタグとWindowsリリース一式を対応付け
```

## 3. 統合後に実施するGit操作（例）

```bash
git status --short
git add -p
git diff --cached --stat
git diff --cached --check
git commit -m "docs: finalize v0.3.0 workshop materials"
```

新規ファイルは内容確認後に`git add -- <path>`、削除した追跡ファイルは`git add -u -- <path>`で個別にステージします。**注意**：`git add docs/`はPPTX・PDFなども一括でステージするため、バイナリを含むディレクトリをまとめて指定しないでください。ステージ後も`git status --short`で対象を確認します。

## 4. タグと配布記録

タグを作成する場合は、対象コミットと配布物の対応を確認し、既存タグを上書きしません。

```bash
git tag -a v0.3.0 -m "Virtual Office Lite v0.3.0 stable baseline"
git push origin <branch>
git push origin v0.3.0
```

配布時はGitタグ、Unity Editor版、Cloud ProjectのEnvironment、WindowsビルドのSHA256、試験結果をリリース情報に記録します。未実施の確認はPASSと記録しません。

## 5. 安定版の保護

- `OfficeOnlineFinalCandidate.unity`を安定版の起動Sceneとして使用する。既存参照を避けるためファイル名は維持する。
- `Scenes/Archive/OfficeOnlineRefined.unity`をロールバック用に残す。
- `OfficeOnlinePolished/Interior/Styled/Online`などは、削除が安全であると検証するまで保持する。
- Editor用生成コードは**本番プレイヤーが動くたびに実行されるわけではない**。勉強会では誤操作を避けるためメニュー実行を主催者に限定する。

## 6. フリーズが再発した場合

1. 画面の`Hold on (busy for ...)`の**処理名**をスクリーンショットで記録。
2. CPU・メモリ・ディスク使用率とEditorの応答を確認。生成メニューを連続再実行しない。
3. 復旧できたら`Scenes/Archive/OfficeOnlineRefined.unity`などの安定版Sceneで切り分け。
4. `%LOCALAPPDATA%\Unity\Editor\Editor.log`の末尾を保管（ログに個人パス・トークン等がないか確認）。
5. `Library/`削除は初期対応にしない。削除が必要な場合は事前にGit・プロジェクトのバックアップを取り、再インポート時間を見込む。
6. 問題が解消しない場合は動作済みタグ・Windows ZIPへ切り戻す。

## 7. 変更を記録するテンプレート

```text
Issue：VO-xxx
変更対象：
変更理由：
Copilotプロンプト：
変更ファイル：
影響範囲：Scene / Prefab / Material / UI / UGS / Netcode
検証：Editor [ ]  Windows [ ]  2クライアント [ ]
ロールバック手順：
```
