# 04｜参加者向け演習と講師の進行

## ねらい

Unity未経験のPHP/Drupalエンジニアが、**完成済みのオンラインバーチャルオフィスを理解し、限定した変更をCopilotで行い、Unityで検証してGitに保存する**こと。認証や通信基盤の自作は行いません。

## 事前準備（主催者）

1. `OfficeOnline.unity` と `OnlinePlayer.prefab` を含む**動作確認済みGitコミット/タグ**を配布する。
2. 対応するUnity Editor版とPackagesを固定し、Windowsビルド版も用意する。
3. 参加者がUnity Editorを使う場合は、各自の利用条件・Editorを準備する。Windowsアプリを試すだけの場合はEditor不要。
4. テストアカウントと参加コードは限定された方法で伝える。**資料・Gitに書かない**。
5. 認証・セッション・同期コードは「閲覧可・演習編集不可」とする。

## 推奨90分プログラム

| 分 | テーマ | 主催者が見せるもの | 参加者の行動 |
|---|---|---|---|
| 0–10 | 完成デモ | Windows版でログイン、参加コード入室 | まず動かす |
| 10–25 | Unity画面 | Hierarchy、Scene、Game、Inspector、Console | GameObjectとComponentを見る |
| 25–40 | PHPとの比較 | `OfficeOnlineApp.cs` と `OfficeOnlinePlayer.cs` | コードの役割を説明させる |
| 40–60 | Copilot演習 | `moveSpeed` の変更 | diff → Play → 挙動確認 |
| 60–75 | 追加演習 | `sprintMultiplier` 変更 | 自分の変更を小さく実装 |
| 75–90 | Git・発表 | Git差分と受入チェック | PR/コミット、振り返り |

2人の接続は主催者が事前実証済みなら当日にも実施。未確認の場合は、単独Playの操作までに縮退できます。

## 参加者が編集してよい範囲

- **推奨**：`OfficeOnlinePlayer.cs` の `moveSpeed`、`sprintMultiplier` など Inspectorへ表示される調整値。実際のInspectorの設定値がスクリプトの初期値より優先される場合があるため、変更箇所と反映結果を確認する。
- **説明のみ**：`OfficeOnlineApp.cs` の認証・セッション管理、`OfficeOwnerNetworkTransform.cs` の同期、`OfficeOnlineSceneBuilder.cs` のScene生成。
- **編集しない**：Cloud Project設定、Packages、ProjectSettings、共通Sceneの再生成、認証・秘密情報。

## GitHub Copilot用プロンプト

### 1. まず説明だけさせる

> `OfficeOnlineApp.cs`、`OfficeOnlinePlayer.cs`、`OfficeOwnerNetworkTransform.cs`の責務を、PHPエンジニアに分かる用語で説明してください。コード変更はしないでください。認証・セッション・入力・位置同期を分けて説明し、重要なメソッド名を示してください。

### 2. 小さな変更

> `OfficeOnlinePlayer.cs` の `moveSpeed` の初期値だけを3.5fから4.5fへ変更してください。他のコード・ファイルは触れないでください。Inspector側の既存値が優先される可能性にも触れ、Unityでの確認手順を示してください。

### 3. 変更差分のレビュー

> 今回のGit差分だけをレビューしてください。認証・Relay・Sessions・権限制御やほかのプレイヤーの同期へ影響がないか確認し、Unityで実施すべき最小限の手動テストを示してください。未検証は未検証と明記してください。

### 4. エラー対応

> 次のUnity Consoleエラーを原因別に説明し、最小限の修正を提案してください。変更前に影響するファイルを列挙し、関連がないコードを修正しないでください。（Consoleから秘密情報を取り除いて貼り付ける）

## 講師が口頭で伝えること

- **Unity Hub**はEditorの管理、**Unity Editor**は3Dの設計・Play、**VS Code+Copilot**はC#の理解・変更、**Git**は差分と復元。
- **Scene**は空間の配置、**Prefab**は再利用するオブジェクト定義、**MonoBehaviour**は振る舞い、**NetworkBehaviour**はネットワーク上の振る舞い。
- 今回は**サーバー側の本人認証・社員限定認可まで満たす製品ではない**。動かせるデモと運用品質は異なる。
- AIがコードを生成しても、Unity EditorのPlay・Build・別PCテストが通るとは限らない。

## 発表フォーマット

1. 何を変えたか（1文）
2. Copilotに何を指示したか
3. 実際に変わったか／予想と違った点
4. どのテストを通したか
5. コミットIDまたはPRへのリンク

講義スライド：[Unity for PHP Engineers（46枚）](training/unity_for_php_engineers_release_extended.pptx)
