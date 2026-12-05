# Unity × GitHub Copilot 実践ハンズオン — 講師進行ガイド（72枚版）

**基準**：Virtual Office Lite v0.3.0 ／ Unity 6000.6.9f1 ／ VS Code＋GitHub Copilot ／ Git  
**構成**：旧65枚に7枚を追加。**最初の6枚の後に「事例・比較・ライセンス」の7枚（07〜13ページ）**を配置。旧07〜65ページは新14〜72ページとなる。  
**推奨**：170分。新規7枚には約10分を使い、細かな利用条件は別冊解説を参照する。

## 新たに追加した7ページ（講師用の話す順番）

| ページ | 内容 | 話すポイント | 目安 |
|---|---|---|---|
| 07 | Unity代表作 | 2D・ARの違いとUnityの用途の幅 | 1分 |
| 08 | ゲーム以外の活用 | Virtual Office Liteと業務の3D体験の関係 | 1分 |
| 09 | Unity / Unreal / Godot | 用途・言語・設計モデル・契約の違い。優劣順位にはしない | 1.5分 |
| 10 | Unity採用理由 | C#、3D Editor、オンライン、Windowsビルド | 1分 |
| 11 | Unityライセンス区分 | Personal / Pro / Enterprise / Industryの基準・例外 | 2分 |
| 12 | 実務の利用判断 | 個人PCなら必ずPersonal可、という誤解を避ける | 2分 |
| 13 | 費用構造 | Editorの契約とUGSの従量課金を分ける | 1.5分 |

## 進行表（170分）

| 時間 | ページ | 実施内容 | 到達確認 |
|---|---|---|---|
| 0–25分 | 01〜13 | 完成デモ・Unityの位置付け・比較・ライセンス | 使用目的と選定理由を説明できる |
| 25–65分 | 14〜26 | Editor・Scene・GameObject・Component・Prefab | Cubeを選択しInspectorで編集できる |
| 65–95分 | 27〜39 | C#、MonoBehaviour、Update、Web処理との違い | WorkshopSpinnerのコードを読める |
| 95–110分 | 40〜48 | Virtual Office v0.3.0の実ファイルとオンライン構成 | Scene / UI / 認証・通信コードの責務を区別できる |
| 110–150分 | 49〜61 | 個人Scene、C#、CopilotでのON/OFF改修 | C#変更を実行・説明できる |
| 150–160分 | 62〜68 | 任意のUSS・Scene、Gitの差分、配布 | Git diffをレビューできる |
| 160–170分 | 69〜72 | 理解度チェック・参考資料・まとめ | 成果物と課題を説明できる |

**短縮版120分**：07〜13のライセンスは事前資料とし、講師は2〜3分で用途別の注意だけ説明。Editor基礎・C#演習の時間を削らない。

## 開催前の準備

- Unity 6000.6.9f1 / Git clone / VS Code / Copilotが使用できるか事前確認する。
- `OfficeOnlineFinalCandidate.unity` と既存のオンライン機能を変更しない。演習用Sceneを新規作成する。
- 公式のUnity Editor Software Termsは **2026-11-16版** を参照した。開催前に改訂の有無を再確認する。
- 社内研修・個人学習・顧客向け受託の区別が必要な場合、会社のライセンス担当へ確認し、主催者個人で利用資格を認定しない。
- 資料に含む代表作品は出典と権利者を尊重する。図版は独自の抽象的なイメージであり、作品画像を転載していない。
- UGSについては無料枠・従量課金条件の最新情報をUnity Dashboardと公式価格表で照合する。

## 実技の主なページ（改訂後）

- **16〜18**：Editor全体、Hierarchy→Inspector、SceneとGameの違いを概念図と実機で説明。
- **20〜26**：Scene・GameObject・Component・Transform・Prefab・Playの関係を実機で確認。
- **29〜39**：C#構文、MonoBehaviour、Update、SerializeField、Consoleを説明。
- **41〜48**：オンラインとUI Toolkitを既存コードに対応付ける（認証コードは演習で編集しない）。
- **50〜54**：個人ブランチ、個人Scene、Cube、`WorkshopSpinner.cs` を作成しPlayする。
- **55〜61**：Copilotに停止スイッチの小変更を依頼し、diffとPlayで検証する。
- **65〜68**：構造QA、Git workflow、Windowsビルドの役割を説明する。
- **69〜72**：理解度確認、公式参照、まとめ。

## 参照する正式ファイル

- Unity Scene：`Assets/VirtualOffice/Scenes/OfficeOnlineFinalCandidate.unity`
- プレイヤーPrefab：`Assets/VirtualOffice/Prefabs/OnlinePlayer.prefab`
- C#：`Assets/VirtualOffice/Online/Scripts/OfficeOnlineApp.cs`
- UI：`Assets/VirtualOffice/Online/UI/OfficeOnline.uxml`, `OfficeOnline.uss`
- 演習C#：`Assets/VirtualOffice/Workshop/Scripts/WorkshopSpinner.cs`（参加者が作成）

## 公式参照

- Unity規約：https://unity.com/legal/editor-terms-of-service/software
- Unityプラン：https://unity.com/products
- Unity UGS料金：https://unity.com/ja/products/gaming-services/pricing
- Multiplayer Services課金：https://docs.unity.com/en-us/mps-sdk/mps-billing
- Unreal Engineライセンス：https://www.unrealengine.com/license
- Godotライセンス：https://godotengine.org/license/

## 注意

各ページのさらに詳しい解説・実演・つまずきポイントは `SLIDE_BY_SLIDE_DETAILED_GUIDE_v030.md` およびPowerPointの講師ノートに収録。PPTXは投影用の要点、別冊は講師・参加者が後で確認する詳細資料。
