# Virtual Office Lite v0.2

Unity 6.3 LTS（Universal 3D）と Unity Gaming Services（Authentication / Sessions / Relay）、Netcode for GameObjects を用いた、**学習用バーチャルオフィス**です。

- 想定：個人の趣味・自主学習、少人数の開発体験
- クライアント：Unity Editor / Windows ビルド
- 基本操作：ID/パスワード認証、オフィス作成、参加コード入室、Capsuleアバター、表示名、WASD移動、退出・ログアウト
- 通信：Unity Cloud の認証・セッション・Relay。独自のPHP/DBサーバーは使用しません
- 制約：**一般公開・企業向け業務システムの品質やアクセス制御を提供するものではありません**

> **動作確認状況（2026-11-22時点）**：主催者から「Unity EditorとWindows版で安定してアクセスできた」との報告あり。2台の別PCを使用した双方向移動同期・切断復旧・複数人数の負荷試験については、記録がまだないため「未記録」です。認証情報・Cloudの設定値・正確なパッケージバージョンは、このドキュメントには含みません。

## どこから読むか

| 対象 | 読む順番 |
|---|---|
| 初めて触る参加者 | [UnityとPHPの違い](docs/05_UNITY_FOR_PHP.md) → [構成とコード](docs/02_ARCHITECTURE_AND_CODE.md) → [参加者向け演習](docs/04_WORKSHOP.md) |
| 主催者（既存環境の確認） | [環境構築・Unity Cloud](docs/01_SETUP_AND_CLOUD.md) → [検証・切り分け](docs/03_VERIFY_AND_TROUBLESHOOT.md) → [Git・リリース](docs/07_GIT_AND_RELEASE.md) |
| 開発・改修担当 | [構成とコード](docs/02_ARCHITECTURE_AND_CODE.md) → [開発ライフサイクル](docs/06_DEVELOPMENT_LIFECYCLE.md) → [Git・リリース](docs/07_GIT_AND_RELEASE.md) |
| ライセンス・安全性を確認する人 | [利用条件・制限・公式情報](docs/08_POLICY_AND_SOURCES.md) |
| 旧教材から移行する人 | [文書統合・移行メモ](docs/09_DOCUMENT_MIGRATION.md) |

## プロジェクトの主要ファイル

```text
VirtualOfficeWorkshop/
├── Assets/VirtualOffice/
│   ├── Editor/OfficeSceneBuilder.cs                 # オフライン空間の生成
│   ├── Scripts/OfficePlayerController.cs           # オフラインプレイヤーの操作
│   ├── Online/
│   │   ├── Editor/OfficeOnlineSceneBuilder.cs      # オンラインScene/Prefabの生成
│   │   └── Scripts/
│   │       ├── OfficeOnlineApp.cs                   # 認証・部屋・簡易UI
│   │       ├── OfficeOnlinePlayer.cs                # 移動・表示名・Camera
│   │       └── OfficeOwnerNetworkTransform.cs      # 所有者主導の位置同期
│   ├── Scenes/OfficeStarter.unity                   # オフライン版
│   ├── Scenes/OfficeOnline.unity                    # オンライン版
│   └── Prefabs/OnlinePlayer.prefab                  # ネットワーク用プレイヤー
├── Packages/                                      # Unityパッケージの固定
├── ProjectSettings/                               # Editor/Build設定
├── .github/                                        # Copilot指示（既存設定を保持）
├── docs/                                           # この統合ドキュメント
└── README.md
```

Scene/PrefabはUnity Editorで生成されるため、**上記と実際のリポジトリを比較し、不足があれば生成後に `.meta` と一緒にコミット**してください。本資料のZIPにはC#コードやProjectSettingsを含めていません。既存の動作確認済みコードを上書きしないためです。

## 主催者がすぐ確認する5項目

1. `OfficeStarter.unity` と `OfficeOnline.unity` が両方ある。
2. `OfficeOnline.unity` がWindows Build ProfilesのScene Listで起動対象になっている。
3. `Packages/manifest.json` と `Packages/packages-lock.json` がGit管理されている。
4. Windows版でログイン・部屋へのアクセスが可能（すでに報告済み）。
5. 参加者用のテストアカウント／参加コードを**公開リポジトリや資料に記載しない**。

## 講義資料

- [PHPエンジニア向けUnity講義スライド（46枚・PPTX）](docs/training/unity_for_php_engineers_release_extended.pptx)
- [同PDF](docs/training/unity_for_php_engineers_release_extended.pdf)

## このリポジトリでの改修ルール

- **C#生成・修正はCopilotの提案を差分レビューし、Unity Editor/Windowsビルドで確認**する。
- 認証・Relay・Netcode・Cloud設定は、初心者演習では変更しない。
- `OfficeOnline.unity` はBuilderを再実行すると**上書き**される。手動変更前にGitコミットか別名保存を行う。
- 会社の顧客情報・社員情報・業務データを本デモへ投入しない。
- アプリの表示名は、本人確認済みのIDではない。認可に利用しない。

## ライセンス

Unity Editor の利用資格とUnity Cloud/UGSの料金・利用条件は別管理です。個人PC/個人アドレスだけで利用資格が自動的に決まるわけではありません。実際の利用主体・用途・収益条件・サービス利用条件を確認してください。[利用条件と公式情報](docs/08_POLICY_AND_SOURCES.md)
