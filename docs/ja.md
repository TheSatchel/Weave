# Weave で始める VRChat アバター改変

[简体中文](../README.md) · [English](en.md) · 日本語 · [skills.sh で見る](https://www.skills.sh/thesatchel/weave) · [スキル一式をダウンロード](https://github.com/TheSatchel/Weave/releases/latest/download/Weave-Codex-Skills.zip)

Weave は、VRChat アバターの制作や改変に使える 4 つの Codex スキルをまとめたものです。Blender で衣装を作るときも、Unity で衣装の貫通を調べたり、表情メニューに着せ替えスイッチを追加したりするときも、必要なスキルだけを選んで使えます。アバターや素体は同梱していません。

## Codex にインストールする

手動で導入する場合は、[最新版のリリースページ](https://github.com/TheSatchel/Weave/releases/latest)から `Weave-Codex-Skills.zip` をダウンロードします。展開して、必要な `vrchat-*` フォルダーをプロジェクトの `.agents/skills/` にコピーしてください。表情メニューの場合は `.agents/skills/vrchat-menu/SKILL.md` という配置になります。同名のスキルを編集している場合は、上書きする前にバックアップを取ってください。

v0.1.1 のスキル ZIP には、各スキルの `LICENSE` が含まれています。ライセンスに記載されている [NOTICE.md](https://github.com/TheSatchel/Weave/blob/v0.1.1/NOTICE.md) は、ソースコード一式のルートにあります。

### コマンドで導入する場合

[Git](https://git-scm.com/downloads) と npm・npx を含む [Node.js](https://nodejs.org/) を用意します。[Skills CLI 1.13.1](https://registry.npmjs.org/skills/1.13.1) には Node.js 22.20.0 以上が必要です。プロジェクトのルートでターミナルを開き、次のコマンドで既定のブランチから 4 つのスキルを導入します。

```sh
npx skills add TheSatchel/Weave --skill "*" -a codex
```

v0.1.1 の ZIP と同じ内容を導入する場合は、代わりに `npx skills@1.13.1 add TheSatchel/Weave@v0.1.1 --skill "*" -a codex` を実行してください。

表情メニューのスキルだけを使う場合は、こちらを実行します。

```sh
npx skills add TheSatchel/Weave --skill vrchat-menu -a codex
```

ガイドも手元に置くなら、[ZIP をダウンロード](https://github.com/TheSatchel/Weave/archive/refs/heads/main.zip)して展開し、`.agents/` があるフォルダーを Codex で開きます。この場合、上のコマンドは不要です。Unity Hub では、ご自身のアバタープロジェクトを開いてください。

> 推奨モデルは **6.3 Astra Ultra** です。作者が制作時に試した範囲では、アバター 1 体あたりの平均使用量は **Pro500 の週間利用枠の約 5〜15%** でした。作業範囲や修正回数によって変わります。

## スキルを選んで日本語で依頼する

Codex で対象のプロジェクトを開き、チャット欄に `$` を入力してスキルを選びます。次の依頼文をそのまま貼り付けても構いません。

| やりたいこと | 依頼文の例 |
| --- | --- |
| [アバターの構成を調べる](../.agents/skills/vrchat-avatar/SKILL.md) | `$vrchat-avatar このシーンが参照する Prefab、素体のメッシュ、メニュー、FX を調べて。ファイルは変更せず、どこから編集を始めればよいか教えて。` |
| [衣装を作る・重ね着を調整する](../.agents/skills/vrchat-wardrobe/SKILL.md) | `$vrchat-wardrobe シャツの上にジャケットを着せたい。腕を上げても窮屈にならないよう、肩と袖のどこにゆとりを持たせればいい？` |
| [衣装の貫通を調べる](../.agents/skills/vrchat-garment-fit/SKILL.md) | `$vrchat-garment-fit 添付の断面図と正面・側面の画像を見比べて。袖口の黒い線が素体の貫通なのか、衣装の折り返しや輪郭線なのかを切り分けて。` |
| [表情メニューと同期を調整する](../.agents/skills/vrchat-menu/SKILL.md) | `$vrchat-menu 靴を履き替えると靴下まで変わる。メニューから FX のアニメーションまでたどって、原因と、今の操作を残せる修正案を教えて。` |

## 初めての着せ替え

1. **Unity でアバターを開く。** Windows では VRChat Creator Companion の `Projects → Create New Project` で `Avatar` を選びます。まずは Unity の `VRChat SDK → Samples → Avatar Dynamics Robot Avatar` からサンプルを開けます。macOS や Linux での準備は[環境構築ガイド](install.md)を参照してください。
2. **素体と衣装を選ぶ。** BOOTH で「アバター名 対応衣装」を検索し、対応バージョンと同梱物を確認します。「〇〇対応」と書かれた衣装にはアバター本体が含まれない場合があります。Blender で形を変えるなら、改変が許可されているか、ボーンとウェイト付きの FBX や Blender ファイルがあるかも確認しましょう。[素体の選び方](base-models.md)
3. **作業用のコピーを作る。** 作者指定のシェーダーや依存パッケージを先に導入し、Unity の `Assets → Import Package → Custom Package` からアバターを読み込みます。元のシーンは別名で保存し、共有されているメニューや FX コントローラーも複製してから編集します。
4. **ジャケットだけを脱ぎ着する。** すでにスイッチがある場合は、その設定をたどります。自分で作る場合は、着用時と非着用時のアニメーションを用意し、FX と Expression Parameters に同名の Bool を追加します。Expressions Menu の `Toggle` にその Bool を割り当てます。脱いだときにシャツと素体が元の状態に戻るか、腕を上げ下げして確認します。[ジャケットの着せ替え手順](workflow.md)

## よくある質問

**肘を曲げたときだけ肌が袖から出るのはなぜ？**

腕を伸ばした状態、曲げる途中、曲げ切った状態を同じ角度から見比べ、肘の内側で素体と袖のウェイトに差がないか調べます。断面図では青が素体、緑が対象の衣装、オレンジが外側の衣装です。奥行きの比較画像で赤く見える範囲だけでは、何 mm 貫通したかは分かりません。[断面図の作り方と読み方](../.agents/skills/vrchat-garment-fit/references/figures.md)

**表情メニューのスイッチを押しても衣装が変わらないときは？**

シーン内の `VRC Avatar Descriptor` を起点に、実際に使われているメニュー、パラメーター名、FX の遷移条件、アニメーションの対象パスを順に確認します。靴の種類を変えても表示されない場合は、「靴を脱ぐ」「靴と靴下を隠す」の設定が残っていないかも確認してください。[メニューと同期パラメーターの設定例](../.agents/skills/vrchat-menu/references/menu.md)

## 素材の取り扱いとライセンス

スキル単体には Weave の `.gitignore` が含まれません。撮影コマンドの例はリポジトリ外の非公開フォルダーで実行し、スキルのパスを実際のインストール先に置き換えてください。購入した素材、Unity プロジェクト、画像、ログはリポジトリの外か、Weave 一式を展開した場合はその中の `local/` に保管してください。Git の除外設定は外部サービスへの送信を防ぐものではありません。オンラインで扱えるデータの範囲は素材ごとの利用規約に従ってください。

Weave のオリジナルのコードと文書には [MITNC-1.0](../LICENSE) が適用され、第 2 条で特定の利用者と用途に制限があります。詳しくは[素材と第三者の権利について](../NOTICE.md)をご覧ください。リンク先の詳しい手順は中国語です。
