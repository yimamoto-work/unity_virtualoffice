# 08｜利用条件・セキュリティ制約・公式資料

## 1. どのような用途か

本プロジェクトは、個人PC・個人Unity IDを使う**趣味・自主学習向けのデモ**を想定しています。会社の業務システムとしての社員認証、勤怠、実際の会議運営などに転用する場合は、要件・ライセンス・セキュリティを再評価してください。

**重要：個人PC/個人メールアドレスを使用することだけで無料の利用資格が確定するわけではありません。** 利用者・収益・利用主体・契約条件・用途に基づいてUnity Editorの規約を確認してください。

## 2. Unity EditorとUnity Cloudの違い

- **Unity Editor（Personal/Pro/Industryなど）**：エディター自体の利用資格・契約条件。
- **Unity Cloud / Unity Gaming Services**：Authentication、Relayなどのクラウド利用規約・無料枠・従量課金・支払い登録条件。
- 無料枠の利用ができることは、Editorの無料版を利用できることを意味しません。
- 料金・無料枠・利用規約は変更されます。**申込時に公式の最新条件を必ず確認**してください。

## 3. このデモのセキュリティ上の制約

| 項目 | デモでの状態 | 実サービスなら必要なこと |
|---|---|---|
| ID/PW | Unity Authenticationを使用 | アカウント復旧、MFA・SSO、登録管理等を検討 |
| プライベート部屋 | Join Codeで参加 | 認可されたユーザーだけ入室できるサーバー側制御 |
| 表示名 | ユーザーが入力した文字列 | 表示名と認証済みIDの紐付け、なりすまし対策 |
| プレイヤー位置 | Owner主導で同期 | 不正座標・チート対策、サーバー側検証 |
| 運用 | ホストPCに依存 | 常設サーバー/ホスト移行、監視・障害復旧 |
| データ | 原則一時状態 | 個人情報保護、保存期間、削除、監査 |
| UI | IMGUIの簡易画面 | 入力検証、アクセシビリティ、保護されたUI |

- テスト用パスワードをCompany SSOや普段の個人サービスのパスワードと共用しない。
- パスワード・トークン・秘密鍵はGitHub、Issue、スクリーンショット、チャットログに貼らない。
- Join Codeは認証情報ではなく、知っている人が参加し得る一時的なコードです。
- Unity CloudのProject IDは一般に秘密鍵ではありませんが、利用権限と誤用防止の観点から、公開範囲とCloud設定を確認してください。
- Unity CloudのOrganization管理者アカウントを全参加者に共有しない。

## 4. 公式資料

- Unity Hub / Editor: https://unity.com/download
- Unity Editorの利用条件: https://unity.com/pages/license-compliance
- Unity Cloud: https://cloud.unity.com/
- UGS Getting Started: https://docs.unity.com/en-us/services/getting-started
- Username & Password認証: https://docs.unity.com/en-us/authentication/platform-signin/username-password
- 認証セッション管理: https://docs.unity.com/en-us/authentication/session-management
- Session作成: https://docs.unity.com/en-us/mps-sdk/create-session
- Sessionコード参加: https://docs.unity.com/en-us/mps-sdk/join-session
- Session退出: https://docs.unity.com/en-us/mps-sdk/leave-a-session
- Session & Netcode チュートリアル: https://docs.unity.com/en-us/mps-sdk/tutorials/build-your-first-session
- Unity Build Profiles: https://docs.unity.com/ja-jp/engine/6000.0/manual/unity-editor/editor-features/build-settings/create-build-profile
- Unity Assetsとmeta: https://docs.unity.com/ja-jp/engine/6000.0/manual/working-in-unity/assets-and-media/asset-workflow/asset-metadata
- Unity Test Framework: https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/test-framework-introduction/getting-started/edit-mode-vs-play-mode-tests

この一覧は教材作成時点の参照先です。最新の利用規約・価格・APIは公式ページで再確認してください。
