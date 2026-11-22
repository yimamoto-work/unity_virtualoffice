# 09｜旧資料からの統合・移行メモ

この文書は**既存Gitプロジェクトへ統合資料を取り込む主催者向け**です。今回のZIPは、**動作確認済みのC#・Scene・Prefab・Packages・ProjectSettingsを一切置き換えません**。

## 1. 統合後の「正本」

- `README.md` を入口とする。
- `docs/01`〜`08`を本編、`docs/09`を移行記録として保持する。
- プレゼン資料は`docs/training/unity_for_php_engineers_release_extended.pptx` と同PDFを正式版とする。
- 古い15枚/29枚のスライド、初期講師ノート、オンライン導入前提の重複資料を**正本としては使わない**。

## 2. 旧ドキュメントの対応表

| 旧資料 | 今回の統合先 |
|---|---|
| Starter `README.md` / `01_SETUP.md` | `README.md` / `01_SETUP_AND_CLOUD.md` |
| Starter `02_ORGANIZER.md` / `06_REHEARSAL_CHECKLIST.md` | `04_WORKSHOP.md` / `03_VERIFY_AND_TROUBLESHOOT.md` |
| Starter `03_EXERCISES.md` / `04_COPILOT_PROMPTS.md` | `04_WORKSHOP.md` |
| Starter `05_TROUBLESHOOTING.md` | `03_VERIFY_AND_TROUBLESHOOT.md` |
| Followup `07_GIT_WORKFLOW.md` / `08_AFTER_SETUP7.md` | `07_GIT_AND_RELEASE.md` / `01_SETUP_AND_CLOUD.md` |
| Followup `09_UNITY_BASICS.md` / `10_TOOL_GUIDE.md` | `05_UNITY_FOR_PHP.md` / `02_ARCHITECTURE_AND_CODE.md` |
| Followup `11_FACILITATOR.md` / `12_PROMPTS.md` / `13_CHECKLIST_AND_RISKS.md` | `04_WORKSHOP.md` / `08_POLICY_AND_SOURCES.md` |
| Online v0.2 `01_INSTALL.md` / `02_ARCHITECTURE.md` | `01_SETUP_AND_CLOUD.md` / `02_ARCHITECTURE_AND_CODE.md` |
| Online v0.2 `03_VERIFY.md` / `05_TROUBLESHOOTING.md` | `03_VERIFY_AND_TROUBLESHOOT.md` |
| Online v0.2 `04_ATTENDEE_WORKSHOP.md` | `04_WORKSHOP.md` |
| Online v0.2 `06_GIT_RELEASE.md` / `07_SOURCES.md` | `07_GIT_AND_RELEASE.md` / `08_POLICY_AND_SOURCES.md` |
| 29枚のPHP入門スライド・15枚の旧入門 | 最新46枚のスライドに集約 |
| 旧Unity開発プロセス・Release資料 | `06_DEVELOPMENT_LIFECYCLE.md` / `07_GIT_AND_RELEASE.md` |

## 3. 既存プロジェクトへの追加手順

1. **現在の動作版を先にGitコミット**し、`git status --short`で状態を確認。
2. ZIPの `README.md` と `docs/` だけをプロジェクトのルートにコピー。既存READMEに独自追記がある場合は先にdiffし統合する。
3. 旧docsの**独自追記が存在しないか**確認。必要なら新資料へ転記する。
4. 過去のMarkdownを残す場合は、`docs/archive/`などに移動して「参考・非正本」と明記する。不要なら個別に`git rm`する。
5. 古いPPTX/PDFは重複してコミットしない。必要ならGit履歴/別アーカイブで保管。
6. `git add README.md docs/` → `git diff --cached --stat` → `git diff --cached --check` → コミット。
7. GitHub上で相対MarkdownリンクとPPTX/PDFの表示・ダウンロードを確認。

**既存の`.github`と`.gitignore`はこのパッケージから変更しません。** もともと導入済みのCopilot指示を維持するためです。

## 4. 動作済みとして扱う内容の基準

「Windows版からも安定してアクセスできた」は主催者の確認済みとしてREADMEに記載しました。2端末同期、5人負荷、切断復旧等は報告がないため未確認です。実証済みに変更するときは`docs/03`の試験項目と日時・使用環境を更新してください。

## 5. 統合後の推奨コミット

```bash
git status --short
git add README.md docs/
git diff --cached --stat
git diff --cached --check
git commit -m "docs: consolidate virtual office lite v0.2 guides"
```

既存ドキュメントを削除/移動した場合は、その差分もステージングしてからコミットします。**`git add .` で不用意に全ファイルを追加しないでください。**
