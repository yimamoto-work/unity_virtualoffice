# 04｜Git・変更管理・トラブル対応

## 1. 基本ルール

- `main`：動作検証済み／配布済みの状態。`release/v0.3.0`：正式版整理。参加者の変更：`workshop/<id>/<topic>`。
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
# docs統合・QAソース追加後
git add README.md docs/ Assets/VirtualOffice/Release/
git diff --cached --stat
git diff --cached --check
# 変更内容に旧docsの移動も含まれることを確認
git commit -m "docs: consolidate v0.3.0 workshop release materials"
```

**注意**：アーカイブ移動がある場合、`git add README.md docs/`で削除・移動が意図どおり扱われたか`git status`を確認してください。`git add -A`は確認前に安易に使用しないこと。

## 4. リリースタグ

受入試験にすべて合格し、`git status`がクリーンである場合に限り：

```bash
git tag -a v0.3.0 -m "Virtual Office Lite v0.3.0 workshop baseline"
git push origin <branch>
git push origin v0.3.0
```

存在するタグを上書きしません。Gitタグ、Unity Editor版、Cloud ProjectのEnvironment、WindowsビルドのSHA256、試験結果を`docs/release/RELEASE_RECORD_TEMPLATE.md`で管理します。

## 5. 安定版の保護

- `OfficeOnlineFinalCandidate.unity`を正式起動Sceneとして採用するが、**現段階では名前を変えない**（GUID参照、Build Profile、ドキュメントが連動するため）。
- `OfficeOnlineRefined.unity`をロールバック用に残す。
- `OfficeOnlinePolished/Interior/Styled/Online`などは、削除が安全であると検証するまで保持する。
- Editor用生成コードは**本番プレイヤーが動くたびに実行されるわけではない**。勉強会では誤操作を避けるためメニュー実行を主催者に限定する。

## 6. フリーズが再発した場合

1. 画面の`Hold on (busy for ...)`の**処理名**をスクリーンショットで記録。
2. CPU・メモリ・ディスク使用率とEditorの応答を確認。生成メニューを連続再実行しない。
3. 復旧できたら`OfficeOnlineRefined.unity`などの安定版Sceneで切り分け。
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
