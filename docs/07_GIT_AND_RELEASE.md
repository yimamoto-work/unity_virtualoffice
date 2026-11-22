# 07｜Git管理・Windowsリリース・改修

## 1. Git管理するもの

| 必ず管理 | 通常管理しない |
|---|---|
| `Assets/` と **すべての対応`.meta`** | `Library/`、`Temp/`、`Logs/`、`Obj/` |
| `Packages/manifest.json` / `packages-lock.json` | `Build/`、`Builds/`等の出力先 |
| `ProjectSettings/` の共有設定 | `UserSettings/`、個人用エディター設定 |
| `.github/`（既存Copilot指示） | ID/PW、アクセストークン、秘密鍵 |
| `README.md`、`docs/` | ローカルキャッシュや一時ログ |

Unityの `.meta` はアセットへの参照GUIDを保持するため、`*.meta` を一括除外しないでください。

## 2. 今回の文書統合コミット

**Gitリポジトリのルート**で実行してください。

```bash
git status --short
# 新しいREADMEとdocsをプロジェクトルートへコピーした後
git add README.md docs/
git diff --cached --stat
git diff --cached --check
git commit -m "docs: consolidate virtual office lite v0.2 guides"
```

旧ドキュメントが別名で残っている場合は、[文書移行表](09_DOCUMENT_MIGRATION.md)を確認し、必要な独自追記を統合してから`git rm <対象ファイル>`を実施してください。**一括削除はしません**。

## 3. 機能変更時のコミット

| 節目 | 例 |
|---|---|
| 既存正常版（作成済みなら再実行不要） | `chore: establish working online baseline` |
| 小さな機能変更 | `feat: adjust office player movement` |
| テスト・バグ修正 | `fix: handle failed session join` |
| 文書整備 | `docs: update cloud setup and workshop guide` |
| 配布版作成 | `git tag -a v0.2.0-demo -m "Verified virtual office demo"` |

> タグは実際の受入条件を満たしたコミットに付与します。二端末同期が未確認の場合、タグ説明で「2端末同期済み」と主張しないでください。

## 4. ブランチ運用

個人の趣味開発としては、`main`を安定版、`feature/*`を変更作業とする簡易方式で十分です。普段の社内開発と同じGitFlowを練習したい場合は、`develop`を追加できますが、必須ではありません。

同一`OfficeOnline.unity`を複数人で同時編集するとコンフリクトしやすいため、参加者は個人ブランチ・個人Sceneで演習し、認証や共通Sceneは主催者が管理します。

## 5. Windowsビルドと配布

1. `OfficeOnline.unity` を開いて保存し、Console赤エラーを解消する。
2. `File > Build Profiles`でWindowsとScene List（先頭がOfficeOnline）を確認する。
3. VersionやDevelopment Buildの要否を確認してBuildする。
4. EXE単体ではなく、付随する`*_Data`フォルダー等を**セットでZIP化**する。
5. Windowsの別環境で起動・認証・入室を試す。
6. ビルドに対応するGit SHA・Editor版・パッケージ版・検証結果・配布日時を記録する。
7. Gitタグを付与し、成果物をGitHub Releasesなどのバイナリ保管先へ置く。通常は**Build出力をGit本体へコミットしない**。

## 6. 改修・ロールバック

- Issue→作業ブランチ→Copilot変更→差分レビュー→Play→Windows Build→必要なら2端末確認→PR→リリース。
- 問題発生時は**過去のGitタグ**から再ビルドできるように、使用Editor版/Packages/Cloud Environmentを記録する。
- Windows向けのロールバックは通常、**前の動作済みWindowsビルド一式の再配布**が必要です。Webサイトのサーバー差し替えとは異なります。
- Unity Cloud側の障害や設定変更はクライアント再ビルドだけで元に戻りません。Cloud変更は別に記録・レビューします。

## 7. コミット直前チェック

```bash
git status --short
git ls-files | grep -E '(^|/)(Library|Temp|Logs|Builds|UserSettings)/' || true
# 意図しないものが表示されたら、コミット前に確認
git diff --cached --stat
git diff --cached --check
```

※Windows PowerShellでは`grep`の代わりに`Select-String`等を使ってください。

**必須**：`.meta`の追跡、キャッシュ除外、パスワード/トークンの未混入、対象Sceneの検証、Git差分確認。
