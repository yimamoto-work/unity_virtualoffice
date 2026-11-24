# 勉強会・参加者ハンズオン（90〜120分）

## ゴール

**完成済みのUnityオンラインオフィスの構成を理解し、認証・通信コードに触れず、個人の変更をGitで管理する。** PHPエンジニアが未知の3D技術に対してCopilotを使う体験を重視する。

## 開始前の主催者準備

- `v0.3.0`のGitコミットとWindows版を固定。Editor版・Unity Cloud Environmentを案内。
- 参加者がUnity Editorを触る場合、各自のライセンス条件と個人PCセットアップを確認。
- 主催者は検証用Cloudのユーザーとセッションを準備。**PW・招待コードをREADME/Gitに保存しない**。
- 参加者は`OfficeOnlineFinalCandidate.unity`の共有原本を直接編集しない。
- 教材の簡単な見た目変更は、個人作業ブランチ・個人Scene複製で実施する。

## 進行表

| 時間 | 内容 | 見せるもの |
|---|---|---|
| 0〜15分 | 完成アプリのデモ | Windows版でログイン、入室、アバター移動 |
| 15〜30分 | UnityとPHPの違い | Scene / GameObject / Component / Prefab / C# / UXML / USS |
| 30〜45分 | プロジェクト構成・Git | `Assets/`, `.meta`, `Packages/`, `ProjectSettings/` |
| 45〜65分 | 演習A：コードの理解 | Copilotに責務を説明させる（**編集なし**） |
| 65〜90分 | 演習B：HUDの変更 | 個人ブランチでUSSを小さく変更、Playで目視確認 |
| 90〜110分 | 演習C：家具の移動 | **複製したScene**で1つの植物を少し移動し、Playで確認 |
| 110〜120分 | Git差分・発表 | 変更対象、レビュー、テスト結果を共有 |

## 演習A：PHPエンジニアがコードを読む

`OfficeOnlineApp.cs`、`OfficeOnlineUi.cs`、`OfficeOnlinePlayer.cs`、`OfficeOwnerNetworkTransform.cs`をVS Codeで開く。Copilotに機能分解を依頼し、**コード変更せず**内容を説明する。

## 演習B：HUDを少し見やすくする（初級）

1. `git switch -c workshop/<id>/hud`（`<id>`は自分の英数字名）。
2. `Assets/VirtualOffice/Final/UI/OfficeV037HudReadable.uss`を読む。
3. **個人ブランチ内に限り**既存クラスのフォントサイズを小幅に調整。未使用の新しいセレクタを勝手に作らず、実際のUXMLと対応するもののみ対象とする。
4. Unity PlayでオフィスHUDを確認。1366×768でも欠けていないか確認。
5. `git diff`で変更がUSSだけか確かめる。
6. リポジトリの共通基準には自動で取り込まない。採用するならPRレビューを行う。

## 演習C：1本の植物を移動する（初級）

1. Unity EditorでPlay停止中、`OfficeOnlineFinalCandidate.unity`を開く。
2. **File → Save As...**から自分用のScene `OfficeWorkshop_<id>.unity` を別名保存。**同じファイル名の上書きは禁止**。
3. Hierarchyの`07 - Polished Office ...` →`06 - Greenery`内の植物を1本選ぶ。
4. InspectorのTransformのX/Zを少し変える（通路を塞がない）。
5. Sceneを保存してPlayし、歩行・見え方・衝突を確認。
6. Git差分を見て、個人Sceneと`.meta`以外に意図しない共有変更がないことを確認。

**注意**：`Tools → Virtual Office → v0.3-4/5/6/7`のScene再生成/配置調整メニューは実行しない。元の生成物を上書きする恐れがあります。

## 演習完了条件

- Copilotの説明を自分の言葉で説明できる。
- 変更ファイルの差分が小さい（認証・通信・Cloud設定に変更なし）。
- UnityのPlayで変化が確認できた／失敗した場合は原因を記録。
- 変更したSceneを共通ビルドに勝手に含めていない。
- 変更点、テスト、復旧方法を短く説明できる。
