# v0.3.0 リリース台帳（記入用）

| 項目 | 記録欄 |
|---|---|
| リリース名 | Virtual Office Lite v0.3.0 |
| 状態 | RC / 承認 / 配布済 / 中止 |
| 日時・タイムゾーン | |
| 実施者 | |
| Gitブランチ | |
| Git SHA（フル） | |
| Gitタグ | `v0.3.0`（受入完了後） |
| Unity Editor | |
| 起動Scene | `OfficeOnlineFinalCandidate.unity` |
| Windows Build Profile | |
| Unity Cloud Project／Environment（秘密情報なし） | |
| Authentication / Multiplayer / Netcodeパッケージ版 | `Packages/packages-lock.json`を参照 |
| 配布ZIP名 | |
| Windows ZIP SHA256 | |
| テスト結果 | `ACCEPTANCE_GATE.md` への参照 |
| 既知制約 | |
| ロールバック先 | `OfficeOnlineRefined.unity`を再ビルド、または直前の安定Windows ZIP |
| ライセンス確認 | |

## Windows ZIPのSHA256（PowerShell）

```powershell
Get-FileHash -Algorithm SHA256 .\VirtualOfficeLite-v0.3.0-Windows.zip
```

## タグ作成（必須試験がすべてPASSした後）

```bash
git status --short
git tag -a v0.3.0 -m "Virtual Office Lite v0.3.0 workshop baseline"
git push origin v0.3.0
```

## 配布方法

Git本体にはビルド成果物を含めず、必要ならGitHub Releases等にWindows ZIPを添付。EXEだけでなく`*_Data`等のファイルを同じ構造で含める。参加者のUnity IDと、アプリ内テストID/PWは混同しない。
