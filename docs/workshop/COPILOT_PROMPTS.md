# 勉強会・GitHub Copilotへの指示例

## 1. 構成を理解する（編集しない）

> このUnityプロジェクトの `OfficeOnlineApp.cs`、`OfficeOnlineUi.cs`、`OfficeOnlinePlayer.cs`、`OfficeOwnerNetworkTransform.cs` の責務をPHP/Drupalエンジニア向けに説明してください。認証、セッション、画面、入力、位置同期を分け、該当するメソッド名とUnity固有のライフサイクルを示してください。**コードや設定は変更しない**でください。

## 2. UXML・USSを理解する（編集しない）

> `OfficeOnline.uxml`、`OfficeOnline.uss`、`OfficeV037HudReadable.uss`、`OfficeOnlineUi.cs`を読んで、画面構造・スタイル・イベント処理の対応を説明してください。HTML/CSSとの違い、既存のクラス／名前がどこから参照されるかを示してください。**コードは変更しない**でください。

## 3. HUDの小規模改修（個人ブランチのみ）

> `OfficeV037HudReadable.uss`の既存のHUD補助テキストを少し読みやすくしたいです。まず影響を受けるセレクタとUXML要素を列挙し、**USSだけ**の最小差分を提案してください。`OfficeOnlineApp.cs`、Netcode、Unity Cloud、UXML、Scene、Prefabは触れないでください。既存表示の崩れを確認する1366×768/1920×1080の試験を示してください。

## 4. 変更差分レビュー

> `git diff`に含まれる変更だけをレビューしてください。変更対象が演習に指定したUSSか個人用Sceneに限定されているか確認し、認証・Relay・Netcode・共通Assetが変更されていたら警告してください。Unity Editorで未検証の事項は「未検証」と表記してください。

## 5. 異常時の分析

> 以下のUnity Consoleログから、原因候補・再現条件・最小限の切り分けを提示してください。修正提案の前に影響ファイルとリスクを示してください。既存Sceneを再生成しないでください。個人情報・トークンはログから除去済みです。

## プロンプトの原則

- 「1回の依頼で全部作り直す」ではなく、**対象ファイル・変更上限・受入条件・禁止対象**を明示する。
- AIの説明・コードは推測を含み得るため、Git差分・Unity Play・Windows検証で確認する。
- 秘密情報、実際のCloudパスワード、会社・顧客情報を渡さない。
