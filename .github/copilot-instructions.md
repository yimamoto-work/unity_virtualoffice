# Unity Virtual Office Workshop — GitHub Copilot instructions

## プロジェクト
- Unity 6.3 LTS / Universal 3D (URP)、Unity未経験者向け教材。
- C#コードからUnity Editorで3Dオフィスの初期Sceneを構築する。
- 参加者の目的は「小さな変更をAIに依頼し、Unity Editorで自分で動作確認すること」。

## 重要なファイル
- `Assets/VirtualOffice/Editor/OfficeSceneBuilder.cs`: エディター専用。`Tools > Virtual Office > Build Starter Office` を実行して初期Sceneを生成。
- `Assets/VirtualOffice/Scripts/OfficePlayerController.cs`: Play時のWASD／マウス移動。
- `docs/03_EXERCISES.md`: 演習内容。

## 厳守事項
1. 1度に小さな変更だけ実施する。コードの意図を簡潔な日本語で説明。
2. Unity公式APIを優先。Unity 6.3 LTSとURPで動く構成を維持。
3. 追加パッケージ、有料アセット、外部API、ネットワーク通信を勝手に追加しない。
4. Unity Editor専用のAPI（`UnityEditor`）を `Editor/` フォルダー外のランタイムスクリプトから参照しない。
5. `OfficeSceneBuilder.Build()` は `OfficeStarter.unity` を上書きするため、上書き前の確認ダイアログを消さない。
6. `GetMaterial` は既存のMaterialを返すため、色の初期値変更だけでは既存Materialに反映されない。色変更時はその制約を説明する。
7. 新旧入力バックエンドへの対応を壊さない。`ENABLE_INPUT_SYSTEM` と `ENABLE_LEGACY_INPUT_MANAGER` に留意。
8. `Library/`、`Temp/`、`Obj/`、`Logs/` の中身やUnity自身が生成するファイルを手作業で編集しない。
9. シーンと既存のプレイヤー操作に影響する変更には、Unity Editorでの確認手順を必ず付ける。
10. AIが実行できないUnity Editorの操作や動作確認を「確認済み」と主張しない。必要な操作をユーザーに明示する。
11. プロジェクト外部の機密情報や認証キーをソースに埋め込まない。

## レビュー時に確認すること
- Unity Consoleにコンパイルエラーがないか。
- 既存の床、壁、デスク、会議エリアが消えていないか。
- WASD＋マウスで移動できるか。
- オブジェクト間に不自然な干渉や歩行を妨げる配置がないか。
- ビルダーを再実行する場合、参加者の手動編集が失われないよう注意喚起しているか。
