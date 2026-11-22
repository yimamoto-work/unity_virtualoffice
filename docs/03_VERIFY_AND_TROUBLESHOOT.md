# 03｜動作確認・受入テスト・トラブル対応

## 1. 検証状態（2026-11-22時点）

| 試験 | 現在の記録 |
|---|---|
| 初期オフラインSceneのPlay | 主催者の過去確認あり |
| Unity Cloud認証・オンラインへのアクセス | 主催者から安定動作の報告あり |
| Windowsビルドからのアクセス | **主催者から確認済みの報告あり** |
| 異なる2台のPCで同時ログイン | **実施結果未記録** |
| 双方向の位置同期と入退室 | **実施結果未記録** |
| 5人同時接続・切断時の復旧 | **未確認** |

※ 既存環境の具体的なEditor版、パッケージ版、日時、テストアカウントの区別は、ローカルの試験記録に追記してください。パスワードは記録しません。

## 2. テストチェックリスト

| ID | テスト | 判定 |
|---|---|---|
| T-01 | `OfficeStarter.unity` をPlayしてWASD操作 | □ |
| T-02 | `OfficeOnline.unity` のPlayでConsole赤エラーなし | □ |
| T-03 | 新規テストID/PWでアカウント作成・ログイン | □ |
| T-04 | 不正PWでログイン拒否 | □ |
| T-05 | 同じIDで再ログイン可能 | □ |
| T-06 | `Create private office` でInvite Codeが表示 | □ |
| T-07 | Windowsビルドからログイン・部屋アクセス | ☑ ユーザー報告 |
| T-08 | PC Bが別IDでコード参加し、双方のアバターを表示 | □ |
| T-09 | PC A/BのWASD操作が相互に反映 | □ |
| T-10 | PC Bの退出でA側からアバター消去 | □ |
| T-11 | Sign out後、未認証で部屋操作できない | □ |
| T-12 | ホストを終了したときの表示・復帰方法を確認 | □ |

`T-07` のチェックは**ユーザーからの口頭/チャット報告**であり、ログや試験証跡が保管されたことは意味しません。

## 3. テスト実施記録のテンプレート

```text
試験日：
Unity Editor版（ProjectVersion.txt）：
OS / Windows版のビルド日時：
Package versions（manifest / lockfile）：
Cloud Project環境（Project IDは末尾など識別できる範囲）：
ホスト/ゲストの端末：
実施ケース：
結果：PASS / FAIL / 未実施
Console / Player.log（秘密情報除去後）：
Git SHA / ビルド名：
未解決事項：
```

## 4. エラーと切り分け

| 症状 | 確認事項 | 対処 |
|---|---|---|
| `Unity.Services`が見つからない | Authentication / Multiplayer Services | Package Managerとmanifestを確認 |
| `Unity.Netcode`が見つからない | Netcode for GameObjects | 導入して再コンパイル |
| `UnityTransport`が見つからない | TransportとSDK互換性 | Packagesのバージョンを確認 |
| Online BuilderがToolsに出ない | `.cs`の配置、Consoleエラー | 最初の赤エラーを解消 |
| Unity Services初期化失敗 | Cloudリンク、ネットワーク | `Project Settings > Services` とConsoleを確認 |
| アカウント作成失敗 | Username & Password、入力条件、重複 | DashboardのIdentity Providerを確認 |
| 参加コードが通らない | Code、同じProject/Environment、ホスト稼働 | 新しいCodeで再試験 |
| 他人のアバターが表示されない | Player Prefab、NetworkObject、Netcodeログ | `OnlinePlayer.prefab`・NetworkManagerを確認 |
| 操作不能 | Game画面フォーカス、カーソル、入力系 | Game画面クリック・Esc・Input設定確認 |
| `No cameras rendering` | Preview Camera / Owner Cameraの状態 | Player PrefabのCameraを確認 |
| BuildでログインUIがない | Scene ListがOffline版 | `OfficeOnline.unity`を先頭へ |
| Builder後に家具が消えた | Online Sceneの再生成・上書き | Gitから復元、生成前にバックアップ |
| Gitが巨大化 | `Library/`等が追跡対象 | `.gitignore` と `git ls-files` を確認 |

## 5. ログ取得の原則

- Unity Editor Consoleでは、最初の赤エラー、発生時刻、操作、Stack Traceを保存する。
- Windows PlayerのログはOSやUnity版に応じたPlayer.logを確認する。取得場所は公式ドキュメントを参照。
- **パスワード、セッショントークン、アクセスキー、Join Code、個人情報は提出前に削除／伏せ字**にする。
- 未検証のまま「本番品質」「2台同期済み」とは記載しない。
