# Unity × GitHub Copilot 実践ハンズオン — 全72ページ詳細解説

> Virtual Office Lite v0.3.0 / Unity Editor 6000.6.9f1 / 改訂72枚版に1ページずつ対応

この資料はスライドでは簡潔に示した内容を、**初めてUnity・C#を触る参加者が手元で追えるように具体化**した別冊です。番号はPowerPointの物理ページ番号に対応します。PowerPointの**ノート表示にも同じ説明**を収録しています。

**スライド本文と別冊の役割**：投影用PPTXは図解・キーワード・操作の節目を示し、本冊は仕組み、操作、起こりやすいミスを詳しく解説します。1枚へ大量の文章を詰め込むと投影で読みにくくなるため、詳細を分離しています。

**進行上の前提**：v0.3.0の正式Scene `Assets/VirtualOffice/Scenes/OfficeOnlineFinalCandidate.unity` は変更せず、個人ブランチの `Assets/VirtualOffice/Workshop/` 内で実習します。C#の例はコンパイル済み・実機確認済みと保証するものではなく、講師PCで事前リハーサルしてください。

---

## 01ページ｜Unityを理解し、

### 詳細な説明
この講義では、完成済みのVirtual Office Lite v0.3.0を教材として、Unityの画面操作とC#の基礎を結び付けます。目標は完成済みのネットワーク機能を改造することではなく、参加者が自分のSceneで小さなComponentを実装し、Copilotの提案を確認して安全に動かすことです。Unity Editor、VS Code、Gitを行き来する開発サイクル全体を一度体験します。

### 画面で確認する操作・実演
最初に完成アプリの室内画面と2人接続の画面を見せ、講義後に参加者が作るCubeの回転機能と比較します。

### つまずきやすい点・注意
講義用ファイルはv0.3.0タグ自体を更新しません。演習は別ブランチで実施します。

---

## 02ページ｜今日の到達目標

### 詳細な説明
到達目標は「ツール名を知っている」ではありません。Hierarchyで対象を選び、Inspectorで値を変え、C#を読んで変更し、Playで効果を確認し、Git diffで自分の変更を説明できることです。最初は手順書を見ながらで構いません。コードを暗記する必要もありませんが、どの変更がどの動作を生んだか説明できる状態を目指します。

### 画面で確認する操作・実演
最後のチェック項目を先に紹介し、何を成果物として提出するかを示します。個人Scene、WorkshopSpinner.cs、ON/OFF動作、Git差分が成果物です。

### つまずきやすい点・注意
Copilotがコードを生成しただけでは合格ではありません。人がレビューし、Unityで検証することが必要です。

---

## 03ページ｜完成アプリ：どんなものを編集する？

### 詳細な説明
Virtual Office Liteは、オフィスを3D空間として表示し、ユーザーがログインして同じ部屋に参加できる小規模デモです。Scene内の机や壁、ライトはUnityのGameObjectとして構成され、ログインや参加処理はC#スクリプトとUnityサービスが担当します。画面で見える一つの機能にも、見た目のAsset・実行コード・設定の複数要素が関わります。

### 画面で確認する操作・実演
ロビー、オフィス、別ユーザーのアバターを画面で見せ、UIと3D空間は別の仕組みで表示されることを指摘します。

### つまずきやすい点・注意
展示用のオンラインSceneは変更せず、個人用Sceneを新しく作ります。

---

## 04ページ｜170分の進行

### 詳細な説明
前半は代表作・比較・ライセンスの概説からUnityの操作と考え方、次にC#とUnity固有のライフサイクル、後半は実際のソースを読みながらCopilotで小さく編集します。環境構築まで当日行うと演習時間が不足するため、Unityのインストール、Git clone、Copilot利用権限は事前確認とします。説明が速く感じる場合は、スライドの講師ノートと本詳細解説を後で参照できます。

### 画面で確認する操作・実演
各区間の終了時に確認する成果物を案内します。Unity画面を開く→Cubeを作る→スクリプトを付ける→回転を止める、の4段階です。

### つまずきやすい点・注意
170分は目安です。初学者が多ければ発展演習を割愛してください。

---

## 05ページ｜01  Unityを知る

### 詳細な説明
Unityを理解するための最初の視点は、ソースコードよりも「画面に存在するものをどう管理するか」です。Unity EditorではSceneの中にGameObjectを配置し、それぞれにComponentを付けて機能を組み合わせます。最初からオンライン機能のコードを見ると複雑なので、Cube一つを例に最小の構造を理解します。

### 画面で確認する操作・実演
Unity Editorの画面に切り替える準備をし、「何かを選ぶとInspectorが変わる」点を最初の観察対象にします。

### つまずきやすい点・注意
Sceneは画像ファイルではなく、オブジェクト配置や参照を保持するUnityアセットです。

---

## 06ページ｜Unityとは何か

### 詳細な説明
Unityは3Dを描画するだけのソフトではありません。オブジェクトの配置、表示、入力、衝突、音声、UI、コード実行などを一体として扱う開発環境と実行エンジンです。Unity Editorは開発者が編集する画面で、ビルド後のPlayerは利用者が起動する実行アプリです。開発中は同じEditor上のPlay機能で試せますが、最終的にはWindowsなどへビルドできます。

### 画面で確認する操作・実演
Editor上部のPlayと、事前に作成したWindows版exeの両方を見せ、実行方法の違いを説明します。

### つまずきやすい点・注意
C#だけを保存しても3D空間が完成するわけではなく、Sceneへの配置・Component追加・参照設定が必要です。

---

## 07ページ｜Unityで作られた代表作

### 詳細な説明
Unity公式の採用事例には、Hollow Knight、Cupheadが紹介されている。Hollow Knightは2Dの探索アクション、Cupheadは手描きアニメーション調の視覚表現が特徴。Unity公式ニュースにはPokémon GOのUnity利用についても記載がある。ここでの目的は作品の優劣を評価することではなく、Unityが2D／モバイル／ARなど異なる体験の土台になり得ると理解することである。スライドの絵は作品の実画像ではなく、ジャンルを表した独自の概念図。

### 画面で確認する操作・実演
公式事例ページを開き、作品ごとに必要な要素が違う点を尋ねる。Hollow KnightはSprite、Cupheadはアニメーション、Pokémon GOは位置情報・ARという違いを挙げてもらう。

### つまずきやすい点・注意
作品画像・ロゴの権利は各権利者にあるため、この配布資料では作品の画像を転載せずオリジナル概念図にしている。採用例は公式公開情報に基づくが、最新の内部実装を断言するものではない。

### 公式出典（2026年11月25日確認）
- https://unity.com/ja/made-with-unity/cuphead
- https://unity.com/ja/made-with-unity/hollow-knight
- https://unity.com/news/unity-technologies-supports-ios-11-and-arkit

---

## 08ページ｜ゲーム以外のUnityの活用

### 詳細な説明
Unityはゲームに限らず、建築設計のレビュー、製造設備のシミュレーション、訓練、ロボットとセンサーの仮想検証にも活用される。Webサイトで静止画像を表示するのとは異なり、ユーザーが3D空間へ入り、その場で視点・移動・操作ができる点が特色。Virtual Office Liteは、オフィスのScene、アバター、マルチプレイヤーという構成を用いた小規模なリアルタイム3Dアプリケーションである。

### 画面で確認する操作・実演
Virtual Office Liteの受付→会議室→執務席へ移動し、「建築レビュー」用途に近い体験だと示す。業務で利用する場合のセキュリティ・ライセンス・運用の違いにも触れる。

### つまずきやすい点・注意
例示した産業用途の制作条件や料金はゲーム用途と異なる場合がある。Unity Industryに関わる条件は後のスライドで説明する。

### 公式出典（2026年11月25日確認）
- https://unity.com/ja/solutions/architecture-engineering-construction
- https://unity.com/solutions/manufacturing
- https://unity.com/solutions/robotics

---

## 09ページ｜Unity・Unreal Engine・Godotを比較

### 詳細な説明
UnityはC#とGameObject／Componentというモデルで開発する。Unreal EngineはC++またはBlueprintを使い、Actor／Componentを中心に構成する。GodotはNode／Sceneを基本単位とし、GDScriptに加えてC#にも対応する（Godotの.NET対応版と対象プラットフォームを確認する必要がある）。表は言語や設計モデル、配布条件の特徴を比較するもので、描画品質や開発生産性の絶対順位を示さない。Unityの利用はプランに応じた条件、Unrealは用途に応じてロイヤリティ・シート、GodotはMITという契約形態の違いがある。

### 画面で確認する操作・実演
参加者に「自分が開発したいものは何か」「主な言語は何を使いたいか」「公開配布するか社内利用か」を問いかけ、選定条件が変わることを確認する。

### つまずきやすい点・注意
Unreal Engineはロイヤリティの対象用途や対象売上に条件があり、単純に一律5%とは限らない。GodotのC#は.NET版の取得など追加条件がある。比較表は2026年11月の概略である。

### 公式出典（2026年11月25日確認）
- https://unity.com/products
- https://www.unrealengine.com/license
- https://godotengine.org/license/
- https://docs.godotengine.org/en/stable/tutorials/scripting/c_sharp/index.html

---

## 10ページ｜今回Unityを選んだ理由

### 詳細な説明
今回の教材は、既存の.NET系言語であるC#を用いて小さな機能を追加する、Unity Editor上で配置を確認できる、Unity Servicesの認証とSessions／Relayを使って複数人接続ができる、Windowsアプリとしてビルドできる、という4点を重視した。その一方で、Unity特有のScene／Prefab／Component、ライセンス区分、外部サービスとの接続など、通常のWeb開発とは異なる学習範囲がある。Unity以外のエンジンでも作れるが、今回の実習目的に合う構成を採用した。

### 画面で確認する操作・実演
実際のコードを4か所開いて対応づける。C#: WorkshopSpinner.cs、Editor: OfficeOnlineFinalCandidate.unity、オンライン: OfficeOnlineApp.cs、ビルド: Windows Build Profile。

### つまずきやすい点・注意
採用理由は教材設計の判断であり、すべての用途でUnityが最適という意味ではない。社内・顧客案件に拡張する際は改めて技術／費用／利用規約を評価する。

### 公式出典（2026年11月25日確認）
- https://unity.com/features/multiplayer
- https://docs.unity.com/en-us/mps-sdk/mps-billing

---

## 11ページ｜Unity Editorのライセンス区分

### 詳細な説明
UnityのEditorプランにはPersonal・Pro・Enterprise・Industryなどがある。2026年11月16日更新のEditor Software Termsによる一般的な財務基準は、Personalは直近12か月で20万米ドル以下、Proは20万米ドル超〜2,500万米ドル未満、Enterpriseは2,500万米ドル以上。ただしIndustry Customerには別のルールが適用され、非ゲーム・非エンターテインメント分野で財務規模が100万米ドルを超える場合にはIndustryが必要になる。Unity公式FAQではIndustry CustomerにPersonalは利用できないとされている。事業者だけでなく、個人でも顧客へ役務を提供する場合は顧客の財務規模が利用資格の計算に関係し得る。ここに示す金額はアプリの売上だけではなく、定義に沿うTotal Finances（収益・資金調達など）の基準である。

### 画面で確認する操作・実演
例として「個人の自主学習」「会社が指示する研修」「企業顧客からの受託」を挙げ、売上0なら必ずPersonal可と結論づけられない理由を説明する。現時点のライセンス最終判断は管理部門で行う。

### つまずきやすい点・注意
用途・契約形態・顧客・組織・財務期間によって要件が異なる。ここにある説明は法的助言ではなく、開催日時点の公式条項を確認するためのガイドである。利用プランの混在や組織内の同時使用にも条件がある。

### 公式出典（2026年11月25日確認）
- https://unity.com/legal/editor-terms-of-service/software
- https://unity.com/ja/pages/license-compliance
- https://unity.com/products

---

## 12ページ｜「個人PCだから無料」とは限らない

### 詳細な説明
個人PCや個人メールアドレスでUnityをインストールしたかどうかは、利用資格を決める唯一の条件ではない。Unity Editor Software Termsでは、個人が第三者へサービス提供する場合には顧客側の財務規模が関係することが明記されている。組織が使用する場合も組織の財務規模を確認する必要がある。社内勉強会が福利厚生や自主的な学習か、業務上の制作・開発・研修か、完成物を事業に利用するのかで評価が変わり得るため、このスライドだけで無料利用を断定しない。

### 画面で確認する操作・実演
参加者へ、会社のアカウント・PC・業務指示・成果物利用の有無をチェックするリストを提示する。迷う場合は正式なライセンス担当者へ確認する判断を練習する。

### つまずきやすい点・注意
個々の利用資格を本講義が認定するわけではない。公式条項や契約の更新があり得るため、開催時に再確認する。

### 公式出典（2026年11月25日確認）
- https://unity.com/legal/editor-terms-of-service/software
- https://unity.com/products

---

## 13ページ｜費用はUnity Editorだけではない

### 詳細な説明
Unity Editorのライセンス契約と、クラウド型のUnity Gaming Services（UGS）の従量料金は別に考える。今回はUnity Authentication、Multiplayer Services Sessions、Relayを利用する。Unity公式のMultiplayer Services課金文書では、Sessionsが内部でLobbyやRelayなどのサービスを利用するため、それぞれの課金に関係し得ると説明されている。さらにVS Codeはエディタ、GitHub Copilotは別契約のAI支援、Asset Store等の素材には個別の利用規約がある。無料枠や単価は変更され得るため、金額を固定せず公式価格表を確認する。2024年に発表されたUnity Runtime Feeは撤回済みであり、古い課金情報に基づかない。

### 画面で確認する操作・実演
Unity Dashboardのサービス利用量画面（実際の課金情報は伏せる）を見せ、Editor契約・UGS課金・Copilot契約を別項目として整理する。

### つまずきやすい点・注意
料金の無料枠、課金単位、サービス構成は更新される。リアルタイムで利用枠や請求額を確認できていないため、参加者には公式ページで開催前に確認してもらう。

### 公式出典（2026年11月25日確認）
- https://unity.com/ja/products/gaming-services/pricing
- https://docs.unity.com/en-us/mps-sdk/mps-billing
- https://unity.com/ja/blog/unity-is-canceling-the-runtime-fee

---

## 14ページ｜コードが画面で動くまで

### 詳細な説明
実装したい機能を「動くまでの流れ」に分けます。たとえばCubeを回す場合、まずCubeというGameObjectをSceneに置きます。次にWorkshopSpinner.csを作成し、そのクラスをComponentとしてCubeに取り付けます。Inspectorで回転速度を設定し、PlayするとUnityがUpdateを呼び続け、Transformが変化します。画面上で回転が見えるのはCameraがCubeを描画するためです。

### 画面で確認する操作・実演
ProjectのC#ファイル、HierarchyのCube、InspectorのComponent、Game画面の回転を順番に指します。

### つまずきやすい点・注意
「コードを作った」「Cubeに付けた」「Sceneを保存した」は別の操作です。

---

## 15ページ｜開発ツールの役割

### 詳細な説明
Unity HubはEditorのインストール版とプロジェクトの起動を管理し、Unity EditorはSceneやPrefabの編集とPlayを担当します。VS CodeはC#やUSSなどのファイル編集、GitHub Copilotは解説・修正案・レビュー補助に使います。Gitはファイル変更履歴の記録と分岐、PowerShellはコマンド実行に使います。Unity Dashboardはオンライン機能のプロジェクト設定で登場します。

### 画面で確認する操作・実演
Unity Hubでclone先を開き、Unity EditorのProjectでC#を選び、VS Codeに移り、Git statusへ戻る一連の画面遷移を見せます。

### つまずきやすい点・注意
CopilotとUnity Editorは別のツールです。Copilotの回答はUnityでの実動作を保証しません。

---

## 16ページ｜Unity Editorの全体画面

### 詳細な説明
Unity Editorには役割の違う複数のウィンドウがあります。Hierarchyは開いているSceneのGameObjectを一覧で示し、Sceneは編集用の3D視点、GameはCameraから見た実行画面です。Inspectorは選択対象のComponentや値を表示・編集し、ProjectはAssets内の資材を探し、Consoleはログとエラーを確認します。同じCubeでもHierarchy・Scene・Inspectorに別の見え方で現れます。

### 画面で確認する操作・実演
EditorでCubeを選択し、Hierarchyの選択状態、Sceneの枠、InspectorのTransformが連動することを見せます。各自も6つの窓を探します。

### つまずきやすい点・注意
資料の操作図は概念図であり、Editorのレイアウトは各PCで異なることがあります。

---

## 17ページ｜① Hierarchyで選ぶ → Inspectorで変更

### 詳細な説明
Hierarchyでオブジェクトを選ぶと、Inspectorがその対象の設定画面になります。CubeならTransformのPosition、Rotation、Scaleに加え、Mesh Filter、Mesh Renderer、Colliderなどを確認できます。値の変更は選択中のGameObjectに反映されますが、同じ名前のAssetをProjectから選んだ場合は対象が異なることがあります。どのウィンドウで何を選んでいるかが重要です。

### 画面で確認する操作・実演
HierarchyでCubeを選択→InspectorのPosition Yを1に変更→Sceneで移動を確認→0に戻す→Ctrl+Sで保存します。

### つまずきやすい点・注意
Play中の変更は停止後に元へ戻ることがあります。基本操作はPlay停止中に行います。

---

## 18ページ｜② SceneとGameは別のビュー

### 詳細な説明
Sceneビューは開発者が自由な視点から配置を見る編集画面です。一方、GameビューはSceneにあるCameraやUI設定を通して、利用者が実際に見る画面です。Sceneで見えているCubeがGameで見えないときは、Cameraの位置・向き・視野などを調べます。Virtual Officeではプレイヤー視点のカメラと、編集用の視点が異なるため、この区別が特に重要です。

### 画面で確認する操作・実演
同じCubeをSceneで表示し、Gameタブへ切り替えて見え方を比較します。必要ならMain Cameraの位置を変えます。

### つまずきやすい点・注意
Sceneビューのカメラ移動は、ゲーム内CameraのTransformを変更したことにはなりません。

---

## 19ページ｜Projectウィンドウとファイルの関係

### 詳細な説明
ProjectウィンドウにはAssets配下のファイルがUnityアセットとして表示されます。WindowsのExplorerで見るフォルダー構造とおおむね対応しますが、Unityは各アセットのメタ情報を使って参照を管理します。たとえばC#、Scene、Prefab、Material、Textureは見た目と用途が異なる別の種類です。UnityのProject内でファイルやフォルダーを移動すると参照が追跡されやすいため、慣れるまではUnity上で操作します。

### 画面で確認する操作・実演
Assets/VirtualOffice/Scenes、Online/Scripts、Prefabsを開き、種類ごとにアイコンやInspectorが変わる様子を確認します。

### つまずきやすい点・注意
.metaファイルを不用意に削除したり、GUIDが変わるような再作成をしたりすると参照が切れることがあります。

---

## 20ページ｜Scene → GameObject → Component

### 詳細な説明
Sceneはオブジェクトを配置する「場」で、GameObjectはScene内に存在する個々の対象、Componentは位置・見た目・動きなどの機能を与える部品です。Prefabは再利用するために保存したGameObject構成のアセットで、Sceneの下位階層にしか存在できないわけではありません。オフィスの椅子を例にすると、椅子のPrefabがProjectにあり、Sceneにはそのインスタンスを複数置けます。

### 画面で確認する操作・実演
Projectで椅子Prefabを選択し、Scene内にある椅子と比較します。InspectorのTransformを見せ、配置したインスタンスの位置が異なることを示します。

### つまずきやすい点・注意
Prefabは「Componentのさらに子」という直列の関係ではなく、再利用・インスタンス化の仕組みです。

---

## 21ページ｜GameObjectとComponentの違い

### 詳細な説明
GameObjectは名前・有効状態・階層などを持つ器です。位置はTransform、描画はRenderer、衝突判定はCollider、独自の動きはC#スクリプトComponent、と役割を追加していきます。Web開発のクラス設計と同じように、責任を小さく分けて組み合わせる考え方が役立ちます。Componentを外すと、GameObject自体は残っていても該当機能が失われます。

### 画面で確認する操作・実演
CubeのInspectorからTransformとMesh Rendererを見つけます。Mesh Rendererを一時的に無効化し、見た目の変化を確認して戻します。

### つまずきやすい点・注意
Componentの削除や無効化は画面表示や衝突に影響するため、演習用Cubeのみで試します。

---

## 22ページ｜Transform：位置・角度・大きさ

### 詳細な説明
Transformは位置Position、回転Rotation、拡大縮小Scaleを表します。Unityの一般的な3D座標系ではXが左右、Yが上下、Zが前後方向です。ただし対象オブジェクトの回転や親子関係によってローカル座標の向きが変わります。オフィスで椅子が逆向きに見えたように、配置位置が正しくても回転の基準軸が違えば意図しない見た目になります。

### 画面で確認する操作・実演
CubeのPosition Yを増減し、Rotation Yを90度に変更し、Scale Xを2にして各差分を目視します。最後に元の値へ戻します。

### つまずきやすい点・注意
ワールド座標とローカル座標、度数法の角度と見た目の正面方向は一致しない場合があります。

---

## 23ページ｜Transformの編集を目で確かめる

### 詳細な説明
操作を一度に複数変えると、どの変更が結果に影響したか分からなくなります。まずCubeのPosition Yだけを1から2に変更し、Sceneビューで上に移動することを確認します。次に元へ戻し、変更を保存します。これは後半のC#演習でも同じで、回転速度の変更・ON/OFF切り替えを一つずつ試し、結果を比較します。

### 画面で確認する操作・実演
参加者自身にInspectorを触らせ、変更前と変更後の値を声に出して確認してもらいます。

### つまずきやすい点・注意
意図しない位置に動いた場合はまずCtrl+Zで戻し、Play状態と選択対象を確認します。

---

## 24ページ｜Prefabとは何か

### 詳細な説明
Prefabは同じ構成のGameObjectを再利用するためのアセットです。Virtual Officeでは机や椅子、植木鉢などをPrefab化することで、複数の場所へ同じ部品を配置できます。Prefab自体を編集すると複数インスタンスに影響する可能性があり、Sceneに置かれた一つだけの変更とは影響範囲が異なります。Prefab VariantやOverrideなどの仕組みは発展項目として扱います。

### 画面で確認する操作・実演
ProjectでOfficeChair.prefabを探し、Hierarchyで配置済みの椅子を選ぶ操作を比較します。

### つまずきやすい点・注意
全体へ変更を反映する意図がなければ、正式版のPrefab Assetを直接編集しないでください。

---

## 25ページ｜Edit ModeとPlay Mode

### 詳細な説明
Edit ModeはSceneやアセットを保存する編集状態、Play ModeはUnity内でアプリを実行する状態です。Play開始時に読み込まれた状態が動的に変わり、ゲーム中の移動やInspector値の変更はPlay停止時に戻ることがよくあります。そのため、変更内容を残すにはPlayを止めてSceneやスクリプトを編集・保存するのが基本です。コードのコンパイルとSceneの保存も別に行われます。

### 画面で確認する操作・実演
Play中にCubeを移動させ、停止後に位置が戻る例を見せます。続いてPlayを止めて変更→保存→再Playの順を確認します。

### つまずきやすい点・注意
Play中の変更を必ず保持できると考えないでください。実行中のSceneを保存しないことが原則です。

---

## 26ページ｜安全な編集の基本動作

### 詳細な説明
演習は既存の完成Sceneを直接変更しません。個人ブランチを作り、Workshopフォルダーに自分用SceneとC#を追加します。これにより、演習が失敗しても基準版を壊さず、Git diffで変更範囲を簡単に説明できます。編集前にどのブランチにいるか、未コミット変更があるか、UnityがPlay中ではないかを確認する習慣を付けましょう。

### 画面で確認する操作・実演
PowerShellでgit status --shortとgit branch --show-currentを表示し、変更前の状態を確認します。

### つまずきやすい点・注意
git cleanやgit reset --hardは未保存の作業を消す可能性があるため、講師の確認なしに使用しません。

---

## 27ページ｜02  C#の基本

### 詳細な説明
C#の構文は難しく見えますが、演習で必要なのは、クラスが機能をまとめること、フィールドが値を保持すること、メソッドが処理を記述すること、そしてUnityが所定のタイミングでメソッドを呼ぶことです。この関係を理解してから、実際にCubeが回転するコードを読みます。まず動く小さな例に限定し、一般的なC#の全機能は今回の必須範囲にしません。

### 画面で確認する操作・実演
次に出てくるCounterクラスの波括弧の範囲を視覚的に確認します。

### つまずきやすい点・注意
Unity固有のAPIとC#言語自体の機能を区別して説明します。

---

## 28ページ｜C#とは何か

### 詳細な説明
C#は.NETエコシステムで使われる汎用プログラミング言語で、Unityではゲームの振る舞いを書くためにも用います。intやfloatなど型を明示して値を扱い、クラスにデータとメソッドを定義します。UnityEngineはC#言語そのものではなくUnityが提供するAPI群です。一般的なC#クラスはUnityのComponentとして自動的に追加されるわけではなく、MonoBehaviourなどの仕組みが関係します。

### 画面で確認する操作・実演
public class Counterとpublic class WorkshopSpinner : MonoBehaviourを比較し、継承の有無を示します。

### つまずきやすい点・注意
C#の構文とUnityのScene/Inspector操作の両方が必要です。

---

## 29ページ｜C#の書き方：クラス・フィールド・メソッド

### 詳細な説明
classは型の定義、int countはそのクラスが持つ整数フィールド、void AddOne()は戻り値を返さないメソッドです。波括弧はクラスやメソッドの範囲を決め、行末のセミコロンは文の終わりを表します。publicは外部からアクセスできる範囲、privateは同じクラスの外から直接アクセスできる範囲を制限します。countはAddOneが呼ばれたときだけ増え、クラスを書いただけでは自動で実行されません。

### 画面で確認する操作・実演
count=0→AddOne()呼び出し→count=1と、実行前後の値を追いかけます。

### つまずきやすい点・注意
CounterはC#の説明用であり、UnityのGameObjectにそのまま取り付けるMonoBehaviourではありません。

---

## 30ページ｜PHPとC#：同じ処理を比べる

### 詳細な説明
PHPとC#には変数、関数・メソッド、条件分岐など共通する概念があります。一方、C#では一般に型を宣言し、クラス内にメソッドを配置し、アクセス修飾子で公開範囲を制御します。今回の比較は、既存のWeb開発経験を活用するためのもので、言語やフレームワークの優劣を示すものではありません。C#のint countとPHPの$countの違いをまず確認し、続いて実行環境の違いへ進みます。

### 画面で確認する操作・実演
PHPの$count += 1;とC#のcount += 1;が同じ意図であることを示し、型宣言と変数記号に注目させます。

### つまずきやすい点・注意
PHPも常駐プロセスで実行できるため、Web開発の典型的な処理モデルとして説明します。

---

## 31ページ｜最初に覚えたい型

### 詳細な説明
intは整数、floatは小数、boolはtrue/falseの真偽、stringは文字列です。UnityのInspectorでは、シリアライズされる型に応じて数値入力欄、チェックボックス、文字列入力欄などが表示されます。回転速度にはfloat、回転の有効・無効にはboolを使うのが自然です。30fの末尾fはfloatリテラルを表します。型の違いは計算や条件式にも影響します。

### 画面で確認する操作・実演
rotationSpeedのfloatとrotateEnabledのboolがInspectorでどの見た目になるか、完成コードを先に見せます。

### つまずきやすい点・注意
すべてのC#型やフィールドが無条件でInspectorへ表示されるわけではありません。

---

## 32ページ｜if・メソッド・戻り値

### 詳細な説明
if文は条件が真のときだけ処理を実行します。!はbool値の否定で、if (!rotateEnabled) は「回転が無効なら」という意味になります。returnはそのメソッドの処理をそこで終了させるため、下に書かれたRotateは実行されません。voidは戻り値がないことを表します。演習ではこの構文を使って、Inspectorのチェックボックスから回転を止めます。

### 画面で確認する操作・実演
rotateEnabled=trueとfalseの2ケースを紙上で追い、UpdateがRotateまで進むかを確認します。

### つまずきやすい点・注意
ifを追加する位置を間違えると、既存の回転処理が常に実行されることがあります。

---

## 33ページ｜Unity用C#：MonoBehaviourとは

### 詳細な説明
MonoBehaviourはUnityのGameObjectに付けるスクリプトComponentの基本的な仕組みです。WorkshopSpinnerはMonoBehaviourを継承し、UpdateなどのUnityイベントメソッドを定義します。transformはこのComponentが取り付けられたGameObjectのTransformを指し、Rotateでその回転を変更します。スクリプトを保存してUnityがコンパイルしても、CubeへComponentとして追加しない限りCubeは回転しません。

### 画面で確認する操作・実演
WorkshopSpinner.csのクラス宣言、[SerializeField]、Update、Rotateを順に指し、Inspectorの表示と関連付けます。

### つまずきやすい点・注意
ファイル名WorkshopSpinner.csとクラス名WorkshopSpinnerを一致させ、同名クラスを重複させないでください。

---

## 34ページ｜Awake / Start / Update

### 詳細な説明
UnityのMonoBehaviourでは、所定の名前を持つイベントメソッドがUnityから呼ばれます。Awakeはオブジェクトの初期化時、Startは有効な状態で最初の更新を迎える前、Updateは通常のフレーム更新ごとに呼び出されます。OnDisableはComponentが無効になる場面でも使います。これらは呼出条件がそれぞれ異なるため、図は基本理解用の簡略表現です。ログの実行順を確認するには各メソッドからDebug.Logを出せます。

### 画面で確認する操作・実演
概念上のAwake→Start→Updateの順を説明し、Updateの中でConsoleログを毎フレーム出すと大量になることを示します。

### つまずきやすい点・注意
重い処理や毎フレームのログ連発はパフォーマンスに影響します。

---

## 35ページ｜Time.deltaTimeが必要な理由

### 詳細な説明
Updateは毎秒決まった回数ではなく、フレーム描画に合わせて呼ばれるため、1回につき1度回すとFPSが高いほど速くなります。Time.deltaTimeは直前のフレームからの経過秒数を示します。回転速度30度/秒にdeltaTimeを掛けると、1フレームで回す角度が計算できます。60FPSなら約0.5度、30FPSなら約1度となり、1秒の総回転量は概ね同じになります。

### 画面で確認する操作・実演
30FPSと60FPSで「フレーム回数×1度」と「30度/秒×経過時間」を比較します。

### つまずきやすい点・注意
物理更新はFixedUpdateなど別の仕組みを使うことがあります。deltaTimeはすべての時間問題を解決する万能手段ではありません。

---

## 36ページ｜SerializeFieldとInspectorのつながり

### 詳細な説明
[SerializeField]はUnityのシリアライズ対象フィールドを指定し、privateのままInspectorで編集できるようにします。privateはC#のアクセス制御、SerializeFieldはUnityの保存・表示に関する指定であり、別の役割です。rotationSpeed=30fは初期値ですが、Sceneに保存されたComponentのInspector値がすでに存在すると、その保存値が優先される場合があります。コードだけを変えてもInspectorの数値が変わらないときはここを確認します。

### 画面で確認する操作・実演
rotationSpeedのコードと、Inspectorに表示されたRotation Speedの欄を同時に見せて変更を確認します。

### つまずきやすい点・注意
UnityのInspectorに出る名称は変数名を読みやすく整形した表示になることがあります。

---

## 37ページ｜コードとInspectorの見え方

### 詳細な説明
C#ファイルとInspectorは、同じフィールドを異なる方法で編集する入り口です。スクリプト側では値の型や処理を定義し、Inspector側では個々のGameObjectに保存する値を調整します。同じWorkshopSpinnerを複数のCubeへ取り付ければ、それぞれ異なるRotation Speedを設定できます。見た目の数値がコード初期値と異なっていても、必ずしも異常ではありません。

### 画面で確認する操作・実演
Cube AとCube Bに同じComponentを付け、Aは30、Bは90に設定するイメージを説明します。

### つまずきやすい点・注意
スクリプトのクラス定義を変える操作と、Sceneインスタンスの値を変える操作を混同しないでください。

---

## 38ページ｜Consoleでエラーを読む

### 詳細な説明
Unity Consoleの赤い行は、コンパイル失敗や実行時エラーを調べる入り口です。C#コンパイルエラーではCS番号、ファイル名、行番号を確認し、該当ソースを開いて括弧や型名などを修正します。実行時例外はビルドに成功しても起こるため、ConsoleのStack Traceを追います。Copilotに相談する場合も、エラーメッセージを正確に伝え、関連するコードだけを根拠に修正案を検討します。

### 画面で確認する操作・実演
例として閉じ括弧を欠いたコードを示し、CS1513などのエラーが何を知らせるか説明します。

### つまずきやすい点・注意
エラーは後続エラーを連鎖させることがあるため、最初の原因から調べます。秘密情報を含むログはAIへ送らないでください。

---

## 39ページ｜一般的なWeb開発とUnityの違い

### 詳細な説明
典型的なWebアプリはHTTPリクエストを受け、処理し、HTMLやJSONなどのレスポンスを返します。Unityの実行アプリはSceneを読み込み、ユーザー操作や毎フレームの更新に反応しながら状態を保ち続けます。UIの見た目も、WebではHTML/CSS/JavaScript等、UnityではUI ToolkitやCamera/Rendererが担当します。ただしWebにも常駐処理やリアルタイム通信があるため、あくまで典型例の比較です。

### 画面で確認する操作・実演
「ボタンを押したら文字が変わる」「Cubeを毎秒回す」という処理で、どのイベントや更新が必要かを比較します。

### つまずきやすい点・注意
言語だけでなく、アプリケーションの実行モデル・エディタの役割・配布形式が変わる点を重視します。

---

## 40ページ｜03  実際のv0.3.0を読む

### 詳細な説明
ここからは、先ほど学んだGameObject・Component・C#の考え方を実際のVirtual Office Liteへ当てはめます。完成アプリにはオンライン機能やUIがあるためコード量は増えますが、最初にファイルの責務を分けて考えると見通しがよくなります。すべてを理解しようとせず、どのファイルが画面・通信・プレイヤーのどれに関係するかを把握します。

### 画面で確認する操作・実演
Assets/VirtualOffice配下のフォルダー構造をProjectとVS Codeの両方で表示します。

### つまずきやすい点・注意
この章の既存通信コードは読むことが目的であり、演習の編集対象ではありません。

---

## 41ページ｜v0.3.0の実行画面を分解する

### 詳細な説明
画面上の壁・机・床・照明はScene内のGameObjectとMaterial、Prefabによって構成されています。プレイヤーの移動とアバター表示はPlayerPrefabとC#スクリプトに関係します。上部の操作UIはUI ToolkitのUXML・USSとC#から成り、ログイン・ルーム作成はOfficeOnlineAppなどのオンライン処理につながります。画面の一部を変更するときは、まず「見た目の変更か、処理の変更か、通信の変更か」を切り分けます。

### 画面で確認する操作・実演
完成画面で机・アバター・HUDをそれぞれ指し、対応するAssetと主要スクリプトの場所を示します。

### つまずきやすい点・注意
見えているGameObjectの位置だけで、すべての処理の実装場所が分かるわけではありません。

---

## 42ページ｜主要ファイルを探そう

### 詳細な説明
OfficeOnlineApp.csは認証・セッションなどの全体的なオンライン状態、OfficeOnlineUi.csは画面と入力イベント、OfficeOnlinePlayer.csはプレイヤーの操作、OfficeOwnerNetworkTransform.csはTransformのネットワーク同期に関係します。OfficeOnline.uxmlとOfficeOnline.ussはUI構造と見た目、OnlinePlayer.prefabはネットワーク上で生成されるプレイヤーのひな形です。Sceneに付いたComponentやInspector参照を辿ることで、C#ファイルと実際のオブジェクトの関係が見えてきます。

### 画面で確認する操作・実演
ProjectでOfficeOnlineFinalCandidate.unity、OnlinePlayer.prefab、Online/Scripts、Online/UIを順に開いて示します。

### つまずきやすい点・注意
名前が似ている旧Sceneや旧生成スクリプトが残っています。正式起動Sceneを間違えないでください。

---

## 43ページ｜UI Toolkit：見た目と処理

### 詳細な説明
UI ToolkitはUnityのUIを構築する仕組みの一つです。UXMLは要素の階層や名前、USSは色・余白・文字サイズなどの見た目、C#はボタン操作や状態に応じた表示更新を担当します。WebのHTMLとCSSに似た考え方を使えますが、利用可能なプロパティやレイアウトの仕組みは完全には同一ではありません。今回のアプリではUIDocumentがPanelSettingsとUXMLを結び付け、OfficeOnlineUiがユーザー操作を扱います。

### 画面で確認する操作・実演
OfficeOnline.uxml内の要素名とOfficeOnline.ussのクラス指定を探し、Unityのロビー画面で該当部分を示します。

### つまずきやすい点・注意
UXML/USSを変えただけで表示が更新されない場合、UIDocumentへの参照やスタイル適用順を確認します。

---

## 44ページ｜ロビー：UXML／USS／C#の成果

### 詳細な説明
完成アプリのロビー画面は、単一の画像として作ったものではありません。ユーザー名表示、ログイン欄、ルーム作成・参加ボタンなどがUI要素として組み立てられています。各要素のIDやclassを追い、USSで見た目を設定し、C#で入力を処理します。UIを変えたいときは、まず要素がどこで定義されているかを調べ、見た目だけならUSS、処理ならC#と判断します。

### 画面で確認する操作・実演
ロビーのボタンを指し、UXMLの構造とC#のイベント処理が別であることを示します。

### つまずきやすい点・注意
要素名やIDを安易に変更すると、C#側の要素取得が失敗する可能性があります。

---

## 45ページ｜オンライン機能の役割

### 詳細な説明
オンライン化したVirtual Officeでは、Authentication、Multiplayer Sessions、Relay、Netcode for GameObjectsが異なる責務を担います。Authenticationはアプリ利用者の認証、Sessionsは部屋への参加などのセッション管理、Relayはクライアント間の通信を中継し、NetcodeはNetworkObjectなどを使って状態を同期します。一つだけ導入すれば複数人表示が完成するわけではありません。画面上の「2/5人」表示はセッション状態、アバターの位置同期はNetcode側の責務と分けて理解します。

### 画面で確認する操作・実演
二人が入室する場面を用意し、ログイン→ルーム参加→アバター同期を段階ごとに説明します。

### つまずきやすい点・注意
Unity ID（開発者のクラウドログイン）とアプリ内テストユーザーの認証は区別します。

---

## 46ページ｜2人接続の流れ

### 詳細な説明
ホストがルームを作成すると参加者は招待コードなどを使って参加し、必要なサービスを通じて同じオンラインセッションへ入ります。その後、ゲーム空間上ではNetworkManagerが関係するオブジェクトの生成や同期を扱います。Unity Relayは通信経路の補助であり、ゲームルールや画面を自動で作ってくれる機能ではありません。参加コードが正しいことと、移動同期が正しいことは別々に検証します。

### 画面で確認する操作・実演
HostとJoinの2画面を並べ、参加人数表示・アバター表示・移動同期を一つずつ確認します。

### つまずきやすい点・注意
ホスト終了時の挙動は実装次第です。自動的なホスト移行が保証されると思わないでください。

---

## 47ページ｜アバターのC#はどこ？

### 詳細な説明
OfficeOnlinePlayer.csなどのプレイヤー関連ファイルは、入力・移動・ネットワーク所有権などの責務を担っています。オンライン環境では、誰がそのプレイヤーを操作できるか、どのクライアントから状態が送られるかを考える必要があります。演習用WorkshopSpinnerはローカルSceneで単独のCubeを回すだけなので、そこまで複雑ではありません。まず簡単なComponentで処理の書き方を理解し、ネットワークコードは読むだけにします。

### 画面で確認する操作・実演
OnlinePlayer.prefab内のNetworkObjectやプレイヤーComponentをInspectorで確認します。

### つまずきやすい点・注意
通信関連のComponentを削除すると、ほかの参加者へ同期できなくなる可能性があります。

---

## 48ページ｜認証情報を扱うときの基本

### 詳細な説明
オンラインサービスを使う開発では、Unity Cloudの設定・アプリ内アカウント・Gitの共有範囲を区別します。パスワード、アクセストークン、秘密鍵、個人が特定できる招待コードなどをGitへ保存したりCopilotに渡したりしないことが基本です。ログを共有するときは先に秘密情報を伏せます。Cloudプロジェクトの公開設定や利用条件は主催者が管理し、参加者は指定されたテスト環境を使用します。

### 画面で確認する操作・実演
安全なエラー共有の例として、エラー番号と関連コードだけを抜き出したメッセージを示します。

### つまずきやすい点・注意
配布用スクリーンショットにもユーザーIDや招待コードが含まれていないか確認します。

---

## 49ページ｜04  Copilotと実際に編集する

### 詳細な説明
ここからは説明を見るだけでなく、自分のPCでコードを動かします。最初はUnity EditorでSceneとCubeを作り、次にVS CodeでWorkshopSpinner.csを保存します。Unityへ戻ってComponentとして取り付け、Playで回転を確認します。最後にCopilotへ停止スイッチを依頼し、提案された差分を読み、ON/OFFを検証します。各操作が別のツールで行われることを意識します。

### 画面で確認する操作・実演
講師は完成形を一度だけ見せ、参加者が自分で再現する時間を確保します。

### つまずきやすい点・注意
正式Sceneを上書きしないために、保存先とブランチ名を最初に確認します。

---

## 50ページ｜演習の準備：個人ブランチとScene

### 詳細な説明
Gitで作業を始める前に、statusで未コミット変更、branchで作業ブランチを確認します。共同利用の基準Sceneを直接編集すると他の参加者の差分と混ざるため、個人用ブランチとWorkshopフォルダーを使います。Unity HubではAssets・Packages・ProjectSettingsのあるプロジェクトルートを開き、演習用Sceneは新規作成します。SceneとScriptのファイル名には参加者IDや用途が分かる名前を付けます。

### 画面で確認する操作・実演
git switch -c workshop/member01/unity-basicでブランチ作成し、新規SceneをWorkshop/Scenes配下へ保存します。

### つまずきやすい点・注意
主催者が配布した演習ベースのブランチから開始し、元のv0.3.0タグを移動しません。

---

## 51ページ｜操作① Unity Editorで新しいSceneを作る

### 詳細な説明
Unity EditorのFileメニューからNew Sceneを作ると、編集対象のSceneが切り替わります。Hierarchyを確認し、GameObjectメニューからCubeを追加します。CubeをExerciseCubeに改名し、InspectorでPosition・Rotation・Scaleをゼロ／1に設定します。Gameビューに見えない場合はMain CameraがCubeを向くように調整します。ここでの目的は、スクリプト以前に「Sceneに物を置き、見える状態にする」一連を習得することです。

### 画面で確認する操作・実演
Scene名がWorkshop_member01.unityであること、HierarchyにExerciseCubeがあること、GameにCubeが見えることを確認します。

### つまずきやすい点・注意
新規SceneのテンプレートによってCameraやLightが存在しない場合は、手動で追加してください。

---

## 52ページ｜操作② Cubeにスクリプトを付ける

### 詳細な説明
C#ファイルはProject上に存在するだけではオブジェクトを動かしません。WorkshopSpinner.csをAssets/VirtualOffice/Workshop/Scriptsに作成し、UnityがコンパイルしてConsoleが0エラーであることを確認します。続いてHierarchyのExerciseCubeを選び、InspectorのAdd ComponentからWorkshopSpinnerを追加します。InspectorにRotation Speedが出れば、クラスがComponentとして認識され、Cubeへ取り付けられたことを確認できます。

### 画面で確認する操作・実演
Componentがない状態では回転しない→Add Componentで追加→回転する、という順で示します。

### つまずきやすい点・注意
class名とファイル名が一致せず、Consoleにエラーがある状態ではComponent検索に出ないことがあります。

---

## 53ページ｜操作③ 初めてのC#を作る

### 詳細な説明
WorkshopSpinner.csの先頭のusing UnityEngineはUnityのAPIを利用するための宣言です。MonoBehaviourを継承するとUpdateイベントを使うComponentを定義できます。rotationSpeedは毎秒何度回るかの設定値で、SerializeFieldによってInspectorから編集できます。Updateは毎フレーム実行され、transform.RotateがY軸方向へrotationSpeed×deltaTimeだけ回します。これは短いコードですが、C#・Unityのライフサイクル・Inspector・GameObjectの関係がすべて含まれています。

### 画面で確認する操作・実演
コードの一行ごとにGameの結果と対応付け、保存→Unityでコンパイル→Cubeへ付与→Playの手順を実施します。

### つまずきやすい点・注意
.cs.txtの例は閲覧用です。AssetsにはWorkshopSpinner.csだけを配置してください。

---

## 54ページ｜操作④ Inspectorの値を変えてPlay

### 詳細な説明
スクリプトにあるrotationSpeedはInspector上でRotation Speedというラベルで表示されます。30に設定すれば1秒間に約30度、90なら約90度回す意図です。Playを止めてInspector値を変更し、再Playして速さの違いを観察します。これにより、C#の定義とScene内の設定値が別であること、コードを変更せずに振る舞いを調整できることが理解できます。

### 画面で確認する操作・実演
参加者に30→90の順で試してもらい、どちらが速いか結果を言葉で説明してもらいます。

### つまずきやすい点・注意
GameにCubeが見えない場合、まずCameraとComponentの状態を調べます。コード全体を書き直す必要はありません。

---

## 55ページ｜Copilotを開き、変更範囲を限定する

### 詳細な説明
Copilotは、質問に答えるだけでなくコード変更案も提示できますが、モードや操作名はVS Codeのバージョンによって変わります。まずWorkshopSpinner.csを開いて処理の説明を依頼し、自分が変更したい点を明確にしてから、対象ファイルだけの小さな差分を作るよう指示します。提案をそのまま受け入れず、変更ファイル一覧とdiffを確認し、Unityに戻ってPlayで動作を確かめます。

### 画面で確認する操作・実演
Copilot Chatを開き、「まず説明だけ、変更禁止」の依頼を実行した後、編集依頼を行います。

### つまずきやすい点・注意
Copilotが成功と返答しても、Unity ConsoleやGameビューでの検証が完了した意味ではありません。

---

## 56ページ｜Copilotへの依頼を分解する

### 詳細な説明
良い変更依頼には、目的、編集対象、実装方針、変更禁止範囲、検証条件を含めます。今回の目的はInspectorから回転を一時停止すること、対象はWorkshopSpinner.csだけ、方法は[SerializeField] bool rotateEnabledを追加してfalseなら回転しないことです。既存SceneやNetwork関連コードは変更禁止です。依頼が曖昧だとCopilotは別の仕組みやファイルまで追加する可能性があるため、小さく限定します。

### 画面で確認する操作・実演
悪い依頼「回転を改善して」と良い依頼「rotateEnabledを追加、変更先1ファイル、条件と確認方法明示」を比較します。

### つまずきやすい点・注意
変更の前に、参加者が望む動作を自分の言葉で説明できるようにします。

---

## 57ページ｜操作⑤ Copilotで停止スイッチを追加

### 詳細な説明
解答例では[SerializeField] private bool rotateEnabled = true;というboolフィールドを追加します。Updateの先頭にif (!rotateEnabled) return;を置けば、チェックがOFFのときRotateへ進まなくなります。trueのときは従来のrotationSpeedとTime.deltaTimeを使った回転を継続します。コードが短くても、追加すべき位置や括弧の構造が正しくないと動作は変わりません。Copilot案をこの期待動作と照合します。

### 画面で確認する操作・実演
rotateEnabledがtrue／falseの2パターンで、Updateがどの行まで進むかを追います。

### つまずきやすい点・注意
このスライドは差分例です。完全なクラスを複数コピーして同名定義を作らないでください。

---

## 58ページ｜操作⑥ 変更案を採用する前に

### 詳細な説明
AIが作成したコードは、自分で書いたコードと同じ基準でレビューします。まず変更されたファイル一覧を確認し、対象がWorkshopSpinner.csだけかを見ます。次に追加されたフィールド、条件分岐、既存Rotate処理が残っていることを確認します。新しいAPIやパッケージを不要に追加していないか、別SceneやProjectSettingsを変更していないかもチェックします。不要な差分は採用せず、必要な部分だけ残します。

### 画面で確認する操作・実演
VS CodeのChanges表示とgit diffを開いて、変更された数行を指しながらレビューします。

### つまずきやすい点・注意
提案コードの文章説明だけではなく、実際に保存されたファイルの差分を確認することが重要です。

---

## 59ページ｜操作⑦ ON/OFFで検証する

### 詳細な説明
追加したRotate Enabledの検証は二つの状態で行います。Play停止中にONにしてPlayするとCubeが回転し、停止してOFFに変更し再Playすると回転しないことを確認します。これだけでなく、Rotation Speedが以前と同じように機能すること、Consoleに赤いエラーがないこと、変更範囲がWorkshopだけであることを確かめます。「動いた」という印象だけでなく、条件ごとの期待結果を明確にします。

### 画面で確認する操作・実演
ON→回転、OFF→停止、再びON→回転の3回を確認します。

### つまずきやすい点・注意
Play停止時に値が戻ることがあるため、必ず停止中にInspector設定を変更してから実行します。

---

## 60ページ｜つまずいたときの修正ポイント

### 詳細な説明
スクリプトが動かない場合、最初に問題の種類を分けます。Consoleが赤ければC#構文や型名、同名クラスの重複を確認します。Consoleが正常でもComponentが見つからなければファイル名とクラス名、アセンブリや配置場所を確認します。ComponentがあるのにCubeが回らなければ、GameObjectの有効状態、Rotation Speed、Rotate Enabled、Camera表示を確認します。原因を絞ってからCopilotへ相談すると無関係なコード改変を減らせます。

### 画面で確認する操作・実演
意図的に回転速度0にした場合とComponentを外した場合を比べ、画面が同じでも原因が違うことを見せます。

### つまずきやすい点・注意
エラー対処として既存OnlineコードやProjectSettingsをまとめて書き換えるのは避けます。

---

## 61ページ｜Copilotの作業をGit差分で確かめる

### 詳細な説明
GitはCopilotが編集した結果を人が確認するためにも役立ちます。git status --shortで変更ファイルを列挙し、git diffで差分を確認します。git diff --checkは余分な空白などの簡易点検です。変更したSceneやC#、それらの.metaは演習成果物として管理しますが、LibraryやTempなど自動生成物は対象外です。コミット前に意図したファイルだけを追加することで、レビューしやすい履歴になります。

### 画面で確認する操作・実演
WorkshopSpinner.csの追加と個人Sceneの追加を確認し、何を変更したか一言で説明してからコミットします。

### つまずきやすい点・注意
git add -Aを無条件で実行せず、まずstatusで秘密情報や意図しない変更がないか確認します。

---

## 62ページ｜05  発展とリリース

### 詳細な説明
必須演習が完了したら、今回使った考え方を既存UIや実オフィスSceneにも適用できます。ただし、発展演習では編集対象が増えるため、正式版を壊さない手順と差分確認がさらに重要になります。C#の基本操作が難しかった参加者は、無理に次の課題へ進まず、WorkshopSpinnerの挙動とコードをもう一度説明できるようにすることを優先します。

### 画面で確認する操作・実演
発展課題としてUIの文字サイズ調整とScene内の植物移動を紹介します。

### つまずきやすい点・注意
ネットワーク機能やアバター改修は今回の必須成果物には含めません。

---

## 63ページ｜追加演習：HUDのUSSを変更する

### 詳細な説明
HUDの表示はUI ToolkitのUSSによって文字サイズや余白、色などを調整できます。変更前にUXML内の要素とUSSのセレクタを対応付け、どの要素を変更するか特定します。CSSと似た書き方でも全てのCSS機能が使えるわけではありません。既存v0.3-7ではHUD用の追加USSも使っているため、適用順や優先度を確認する必要があります。個人ブランチで小さな見た目変更を行い、Game表示を確認します。

### 画面で確認する操作・実演
OfficeV037HudReadable.ussの文字サイズの定義を読み、どこに作用するかを推測してから変更します。

### つまずきやすい点・注意
見た目変更でも共有UIに影響し得ます。元の正式Sceneや公式スタイルを上書きしない演習設計にします。

---

## 64ページ｜追加演習：既存Sceneをコピーして編集

### 詳細な説明
Sceneの発展演習では、OfficeOnlineFinalCandidate.unityを直接編集せず、個人名のSceneを複製して改変します。植物の位置を変えるだけでも、Hierarchyでオブジェクトを探す、InspectorでTransformを変更する、Sceneを保存する、Git差分を見る、という重要な操作が含まれます。Prefab AssetではなくScene内のインスタンスを選択しているかにも注意します。見た目が変わればGame表示とカメラ視点で確認します。

### 画面で確認する操作・実演
個人Sceneの植物一つだけを少し移動し、正式Sceneと比較します。

### つまずきやすい点・注意
複数のオブジェクトを同時編集していないか、重なりやすり抜けが増えていないか確認します。

---

## 65ページ｜構造QAと動作試験は別

### 詳細な説明
構造QAはSceneやPrefab、UIアセットの存在と参照を調べるものです。Errors=0、Warnings=0でも、Windows版でログインできる、通信が切れない、アバターが同期する、FPSが十分、という保証にはなりません。Console、Play、構造QA、Windowsビルド、2人接続試験はそれぞれ異なる欠陥を検出します。勉強会で行うC#の小さな演習でも、コンパイル成功と実際の回転・停止の確認を分けます。

### 画面で確認する操作・実演
v0.3.0で実施した構造QAと2人接続の確認内容を比較します。

### つまずきやすい点・注意
レポートに書かれていない項目を「検証済み」と扱わないでください。

---

## 66ページ｜Gitから起動・保存・共有まで

### 詳細な説明
Gitでソースを共有するには、誰がどのブランチで何を変更したか分かるようにします。参加者は基準コミットから個人ブランチを作り、演習用Sceneとスクリプトを追加して差分を確認します。Unityの.metaやPackages/manifest.json、ProjectSettingsは再現性に関係しますが、Libraryなどの生成キャッシュはGitに入れません。複数人で共有する場合はPRで差分を確認し、正式な基準タグは維持します。

### 画面で確認する操作・実演
git status、git diff、git add -- <files>、git commit、git log -1を順に示します。

### つまずきやすい点・注意
タグv0.3.0の位置を後から動かすことは、再現可能な基準版という役割を壊します。

---

## 67ページ｜Windowsビルドとソースの違い

### 詳細な説明
Unity EditorからWindows向けにBuildすると、exeと_Dataフォルダーなどの実行用ファイルが生成されます。これは参加者が直接起動する配布物で、開発者が編集するAssets/Packages/ProjectSettingsとは異なります。Build ProfilesでどのSceneが起動対象かを指定し、正式版ではOfficeOnlineFinalCandidate.unityが対象です。exeだけをコピーすると動かないため、必要なビルドファイルをまとめて配布します。

### 画面で確認する操作・実演
Windows Build ProfileのScene Listと、ビルド出力フォルダーの構造を画面で見せます。

### つまずきやすい点・注意
ビルド生成物は通常Gitへコミットせず、配布ストレージやReleasesで管理します。

---

## 68ページ｜安全対策と改修範囲

### 詳細な説明
今回の演習では、成功するために変更範囲を小さく設定します。認証、Relay、Netcode、Build Profileなど共同利用に影響する設定は原則として変更しません。個人のWorkshop SceneとC#だけを対象にして、動作確認とGitレビューを行います。Copilotを使う際もパスワード、トークン、接続コード、個人データを入力せず、不要なコード生成や依存追加を認めない方針です。

### 画面で確認する操作・実演
想定外のファイルがChanges一覧に現れたとき、採用せず確認する判断例を示します。

### つまずきやすい点・注意
テストアカウントでも機密情報を扱う基本姿勢は変わりません。

---

## 69ページ｜理解度チェック：その場で答える

### 詳細な説明
理解度確認は用語の暗記より、実際の操作やコードに結び付けて答えてもらいます。HierarchyとProjectの違い、SceneとGameの違い、MonoBehaviourとSerializeFieldの役割、Time.deltaTimeが必要な理由、Copilotの変更案をレビューすべき理由を質問します。可能であれば参加者自身のUnity Editorで対象ウィンドウやコード行を指しながら回答してもらいます。

### 画面で確認する操作・実演
二人一組で、一方が説明し他方が実際のEditor操作を確認する形式にします。

### つまずきやすい点・注意
説明が難しい場合は例を見ながら言い直してもらい、操作ができているかを優先評価します。

---

## 70ページ｜模範的な確認ポイント

### 詳細な説明
Hierarchyは現在のSceneに配置されているGameObjectの一覧、ProjectはAssetsのファイルやPrefab、Sceneの一覧です。Sceneビューは編集用、GameビューはCameraからの実行表示です。MonoBehaviourはComponentとしてスクリプトを使う仕組み、SerializeFieldはUnityがフィールド値を保存・Inspector表示するための指定です。deltaTimeはフレーム間の経過秒で、処理速度をFPSに依存しにくくします。Copilotの変更案は根拠と差分、Unityでの実動作を確認して初めて採用できます。

### 画面で確認する操作・実演
参加者にスライドを見ずに自分の言葉で要点を説明してもらいます。

### つまずきやすい点・注意
短い正答でも、具体的な実ファイルと操作に結び付いていれば十分です。

---

## 71ページ｜公式ドキュメントを調べる場所

### 詳細な説明
学習後に新しいAPIを使う際は、検索結果やCopilotの説明だけで判断せず、Unityの公式マニュアルやScript Referenceでシグネチャ、対応バージョン、制限を確認します。Editorの窓についてはUnity Manual、UpdateやTransformについてはScript Reference、Copilotの操作についてはVS CodeおよびGitHubの公式資料を参照します。資料はUnity 6000.6.9f1を基準にしていますが、製品の画面やサービス仕様は変わるため、開催時点の確認が必要です。

### 画面で確認する操作・実演
Updateの公式リファレンスを開き、いつ呼ばれるか、戻り値やメソッド名の条件を確認する方法を示します。

### つまずきやすい点・注意
古いバージョンの記事の手順を現在のEditorに無条件で適用しません。

---

## 72ページ｜読む → 作る → 変える → 確かめる

### 詳細な説明
勉強会で身に付けたいのは、UnityやC#のすべてを理解することではなく、新しい開発環境でも小さく試し、根拠を確認して変更を進める姿勢です。今日作ったWorkshopSpinnerは小さな機能ですが、Scene、GameObject、Component、C#、Inspector、Play、Copilot、Gitという開発の主要要素が含まれています。次の学習ではUI Toolkitの変更や既存オフィスの改修へ発展できます。

### 画面で確認する操作・実演
各参加者が「どこを変えたか」「何がどう動いたか」「Copilot提案のどこを採用したか」を一言ずつ共有します。

### つまずきやすい点・注意
v0.3.0は安定版として保持し、アバター改善などの次の機能開発は別ブランチで行います。

---

## 補足A｜C#演習の全体像（ページ43〜54）

1. 個人ブランチを作成し、`Workshop_member01.unity` を作成する。
2. Hierarchyに`ExerciseCube`を置き、InspectorのTransformで位置を確認する。
3. `Assets/VirtualOffice/Workshop/Scripts/WorkshopSpinner.cs` を作成する。
4. Unity Consoleのコンパイルエラーが0件であることを確認し、CubeにComponentを追加する。
5. `rotationSpeed=30`と`90`で回転速度を比較する。
6. Copilotに**説明のみ**を依頼し、理解してから`rotateEnabled`追加を依頼する。
7. 変更範囲を1ファイルに限定し、Git差分・Console・Playで動作を確認する。

### 変更前のコード

```csharp
using UnityEngine;

public class WorkshopSpinner : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 30f;

    private void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }
}
```

### ON/OFFを追加した後のコード

```csharp
using UnityEngine;

public class WorkshopSpinner : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 30f;
    [SerializeField] private bool rotateEnabled = true;

    private void Update()
    {
        if (!rotateEnabled)
        {
            return;
        }

        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }
}
```

**注意**：この2つのクラスを同時に `.cs` ファイルとしてAssetsへ置くと同名定義が重複します。変更前と変更後は比較用であり、実装ファイルは`WorkshopSpinner.cs`一つだけにします。

## 補足B｜参加者が困ったときの切り分け

| 症状 | 最初に確認すること |
|---|---|
| ScriptがComponentの候補に出ない | Console、クラス名とファイル名、スクリプト保存場所 |
| CubeがGame画面に映らない | Main CameraのPosition・Rotation、SceneとGameの違い |
| Cubeが回転しない | Component付与、GameObject有効、Rotation Speed、Rotate Enabled |
| Inspectorに値が現れない | `SerializeField`、フィールド宣言、Unityコンパイル結果 |
| Copilotが無関係なファイルを変更 | 変更の採用を止めて差分を確認し、対象ファイルを限定して再依頼 |
| Play停止後に値が戻る | Play中に値を変更していないか、Sceneが保存済みか |
| ネットワークに接続できない | 自作Spinnerの問題と切り分け、Cloud環境・アカウント・サービス設定を確認 |

## 補足C｜Gitで成果物を確認する

```powershell
git status --short
git diff --check
git diff -- Assets/VirtualOffice/Workshop/
```

新規ファイルは通常の`git diff`では内容が表示されません。`git add -- <対象ファイル>`でステージング後に`git diff --cached`を確認してください。`.meta`ファイルも必要なものは含め、`Library/`、`Temp/`、Windowsビルド生成物などを入れないようにします。

## 参考資料

- `docs/workshop/PARTICIPANT_WORKBOOK_v030.md`（実際の演習手順）
- `docs/workshop/C_SHARP_QUICK_REFERENCE_v030.md`（C#早見表）
- `docs/workshop/COPILOT_PROMPT_CARDS_v030.md`（Copilotへの依頼例）
- Unity Manual / Script Reference（Unity 6000.6）
- VS Code / GitHub Copilotの公式ドキュメント（操作名はバージョンで変わる場合があります）


## 参考：ライセンスを確認する際の実務チェック

1. **主体**：個人として利用するのか、法人・団体が利用するのか。
2. **用途**：ゲーム・エンターテインメントなのか、産業用アプリ／研修／業務なのか。
3. **契約関係**：第三者への制作や役務提供なのか。顧客側の財務規模が関係するか。
4. **財務基準**：直近12か月の対象となる収益・調達額等を、Unityの定義で評価したか。
5. **配布と同時利用**：Editorのシート・組織内のプラン混在・自動化への条件を確認したか。
6. **付随契約**：Unity Gaming Services、GitHub Copilot、サードパーティアセットの条件を分けたか。
7. **再確認日**：勉強会の開催日と利用を開始する時点で、最新規約を再確認したか。

このチェックリストは法的助言や利用許可を保証するものではありません。
