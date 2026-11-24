# 01｜主催者向け：セットアップとUnity Cloud

**この章は初回構築と再現手順を統合したものです。** すでにWindows版で動作している環境は、再作成せず設定確認に使用してください。

## 1. 必要なもの

| 分類 | 内容 | 備考 |
|---|---|---|
| Unity Hub | Editorのインストール・管理 | Unity IDでサインイン |
| Unity Editor | Unity 6.3 LTS / Universal 3D | `ProjectSettings/ProjectVersion.txt` の実バージョンに合わせる |
| VS Code / GitHub Copilot | C#編集・差分確認 | VS CodeのUnity拡張を利用 |
| Git | バージョン管理 | Unity向け `.gitignore` が必要 |
| Unity Cloud | 個人用のCloud Project | Authentication、Sessions、Relay |
| Windows PC | Editor検証／Windows Player検証 | 2台確認では別PCを推奨 |

> **注意**：以前のZIPは「既存のUnityプロジェクトへの追加教材」であり、単独でUnity Hubから開ける完成プロジェクトではありません。現在動作しているプロジェクトを基準にしてください。

## 2. 初回セットアップ（未導入PCのみ）

1. Unity Hubから、共有リポジトリの `ProjectSettings/ProjectVersion.txt` に記載されたUnity Editorをインストールする。必要に応じてWindows Build Supportも入れる。
2. プロジェクトをローカルディスクへcloneし、Unity Hubで **Add project from disk** から開く。初回のPackage Importが完了するまで待つ。
3. VS Codeの **Unity（Microsoft）** 拡張機能を導入し、Unity Editorで `Edit > Preferences > External Tools` の外部スクリプトエディターをVS Codeに設定する。
4. `Window > Package Management > Package Manager` で次のパッケージを確認する。Git管理されたManifestとlockfileが優先。

| 名前 | Package ID | 用途 |
|---|---|---|
| Authentication | `com.unity.services.authentication` | ユーザー名／パスワード |
| Multiplayer Services | `com.unity.services.multiplayer` | Sessions / Relay接続 |
| Netcode for GameObjects | `com.unity.netcode.gameobjects` | ネットワークオブジェクト同期 |
| Unity Transport | `com.unity.transport` | Transport層。依存導入の場合あり |
| Multiplayer Play Mode | `com.unity.multiplayer.playmode` | 任意。Editorでの複数人検証 |

パッケージ更新を無断で実施しないでください。**実際に動作したバージョンは `Packages/manifest.json` と `Packages/packages-lock.json` を参照**します。

## 3. Unity Cloud Project

1. 個人Unity IDで [Unity Cloud Dashboard](https://cloud.unity.com/) にログインする。
2. 個人のOrganizationと、今回利用するCloud Projectを確認する。なければ新規作成する（例：`VirtualOfficeLite`）。
3. Unity Editorで `Edit > Project Settings > Services` を開き、**同じCloud Projectにリンク**する。現在のUnityバージョンによって表示名は多少異なる。
4. Dashboardの Authentication / Player Authentication 設定で **Username & Password** のIdentity Providerを有効化する。
5. Multiplayer / Relayの設定と、サービスの利用条件・無料枠・支払い登録要否を確認する。
6. **Unity CloudのProject ID・利用Environmentが一致**していることを確認する。初期コードは`UnityServices.InitializeAsync()`を使い、Environmentを明示的に切り替えていないため、通常は既定の `production` が使われる。新しいEnvironmentを作成するだけでは自動的に切り替わらない。

> **区別するアカウント**：Unity ID＝Editor/Dashboardへのログイン。Unity Authenticationのテスト用ID/PW＝バーチャルオフィス内でログインするためのアカウント。別物です。

## 4. 既存オンラインコード・Scene

既存の正常動作するUnityプロジェクトに、少なくとも以下が必要です。

```text
Assets/VirtualOffice/Online/Editor/OfficeOnlineSceneBuilder.cs
Assets/VirtualOffice/Online/Scripts/OfficeOnlineApp.cs
Assets/VirtualOffice/Online/Scripts/OfficeOnlinePlayer.cs
Assets/VirtualOffice/Online/Scripts/OfficeOwnerNetworkTransform.cs
Assets/VirtualOffice/Scenes/OfficeOnline.unity
Assets/VirtualOffice/Prefabs/OnlinePlayer.prefab
```

初めてOnline Sceneを生成する場合だけ：

1. 先に上記パッケージを追加してC#の赤エラーを解消する。
2. `Tools > Virtual Office > Build ONLINE Office Lite` を実行する。
3. `OfficeOnline.unity` / `OnlinePlayer.prefab` が作られることを確認する。
4. **Builder再実行はOfficeOnline Sceneを上書きする**。既に手動編集したSceneがある場合は実行しない。

`OfficeStarter.unity` は別のオフラインSceneとして保持します。

## 5. Editorでの動作確認

1. `OfficeOnline.unity` を開き、Consoleの赤エラーがないことを確認する。
2. Playボタンを押す。
3. `Create TEST account (demo only)` でテストアカウントを作成する。認証用パスワードは他サービスで使用しているものを使わない。
4. `Create private office` を実行してInvite Codeを確認する。
5. `Leave office` → `Sign out` → `Sign in` を確認する。

Unity Authenticationのアカウント作成は**実際のCloud上のユーザー作成**です。テストアカウントでも適切に扱ってください。

## 6. Windows向けビルド

1. `File > Build Profiles` でWindowsのBuild Profileを選択する。
2. Scene Listに `Assets/VirtualOffice/Scenes/OfficeOnline.unity` を加え、**最初の起動Scene**にする。
3. Buildを実行し、生成した `.exe` と `_Data` フォルダー等を一式で保管する。
4. EditorではなくWindows版の起動、ログイン、入室を確認する。実際の確認記録は[検証記録](03_VERIFY_AND_TROUBLESHOOT.md)へ記載。

## 7. 他メンバーへ配布するとき

- **ソースを編集する人**：Unity Editorの個別利用条件を確認し、Git clone、対応バージョンで開く。Cloud側の管理操作には適切なOrganization権限が必要。
- **完成アプリのみ使う人**：Windowsビルド一式とテスト用のゲーム内アカウントを別経路で共有。**Unity Editor/Hubのインストールは通常不要**。
- Join Codeはホストが部屋を作った後、限定された参加者へ送付する。

## チェック欄

- [ ] Unity Editorの正確な版を記録した
- [ ] Unity Cloud Projectにリンクした
- [ ] Username & Passwordが有効
- [ ] Unity EditorのPlayでログイン可能
- [ ] Windowsビルドでログイン可能
- [ ] Gitへの秘密情報混入がない
- [ ] 利用規約とCloud利用条件を確認した
