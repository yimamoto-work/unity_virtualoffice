# v0.3.0 正式リリース受入試験

> 自動チェックで`Errors: 0`でも、**ゲーム実行・クラウド接続・マルチプレイヤー・負荷・ビルド・ライセンスの合格ではありません**。

- テスト日：＿＿＿＿
- 主催者：＿＿＿＿
- Unity Editor：＿＿＿＿（報告版 6000.6.9f1）
- Git SHA：＿＿＿＿
- 対象Scene：`OfficeOnlineFinalCandidate.unity`
- Windowsビルドファイル：＿＿＿＿
- Unity Cloud Environment：＿＿＿＿（**認証情報は記載しない**）

| ID | 優先 | テスト・受入条件 | 結果 (PASS/FAIL/未実施) | 証跡・備考 |
|---|---|---|---|---|
| S01 | 必須 | Unity Consoleに赤いコンパイルエラー0件 | | |
| S02 | 必須 | 追加のv0.3.0最終Scene構造QAが0 Error | | |
| S03 | 必須 | Unity EditorでFinalCandidate SceneがPlayできる | | |
| S04 | 必須 | 正しいID/PWでログイン・ログアウトでき、誤PWは拒否される | | |
| S05 | 必須 | ホスト作成・参加コード・退室・ロビー復帰が動く | | |
| S06 | 必須 | **2つの別プロセス**で異なるIDを使い双方向アバター同期が確認できる | | |
| S07 | 必須 | ホスト終了時にゲストへ切断案内が出て、再操作可能 | | |
| S08 | 必須 | ESCメニュー・カーソル切替・WASD/Shift操作が動く | | |
| S09 | 必須 | Windows Build Profileの起動SceneがFinalCandidateである | | |
| S10 | 必須 | Windows EXE+Data一式を別フォルダーで起動できる | | |
| S11 | 必須 | GitのクリーンcloneでSceneの参照切れなく開ける | | |
| S12 | 必須 | .meta、Packages、必要なMaterial/Texture/PrefabがGit管理済み | | |
| S13 | 必須 | ID/PW・token・Cloud秘密鍵・PC固有ログが配布物に含まれない | | |
| S14 | 必須 | 利用者のライセンス条件、Cloud料金枠、素材利用条件を確認 | | |
| V01 | 推奨 | WORKSPACE/MEETING/LOUNGE/VIRTUAL OFFICEの文字が正面から読める | | |
| V02 | 推奨 | 執務席4脚・会議椅子6脚が正しい方向へ配置されている | | |
| V03 | 推奨 | 受付の植物がサインを遮らず、通路を塞がない | | |
| V04 | 推奨 | 天井・照明に不自然な黒線、ちらつき、強い白飛びがない | | |
| V05 | 推奨 | 1366×768、1920×1080でHUD/UI欠けがない | | |
| V06 | 推奨 | 対象PCでFPS、CPU/メモリに許容外の問題がない（測定値を記録） | | |
| V07 | 推奨 | `Hold on`フリーズの再発を監視し、再現時はログ採取 | | |

## 判定

- **正式版OK**：必須S01〜S14すべてPASS。推奨項目のFAIL・未実施は残課題として記録。
- **RC継続**：必須に未実施またはFAILがある。`v0.3.0`タグは付けない。
- **履歴の区別**：以前の`OfficeOnlinePolished`に対する構造QA「0/0」は**FinalCandidateを検査した結果ではない**。最終Sceneに対して改めて検証する。

## 証跡

スクリーンショット、Console結果、2クライアント試験ログ、Windows ZIPのSHA256、クリーンclone結果をローカルの安全な場所に保存。秘密情報を含む場合はマスクして共有する。
