# RoundsMod

Steamゲーム「ROUNDS」のMOD(BepInEx + UnboundLib)。

## 必要なもの

- ROUNDS(Steam版)
- .NET SDK
- r2modman のプロファイル(BepInExPack_ROUNDS と UnboundLib を導入済みのもの)

## ビルド

```powershell
dotnet build src                    # ビルドのみ
dotnet build src -p:Deploy=true     # プロファイルにもコピー
```

コピー後、r2modman で対象プロファイルを選び「Start modded」で起動する。

参照・コピー先のプロファイルは既定で `ru2`。変える場合は `Local.props.user` をルートに作る(git管理外):

```xml
<Project>
  <PropertyGroup>
    <ProfileName>my-dev-profile</ProfileName>
  </PropertyGroup>
</Project>
```

## カードの追加

1. `src/Cards/` に `CustomCard` を継承したクラスを作る(`HeavyShot.cs` 参照)
2. `src/Plugin.cs` の `Start()` に `CustomCard.BuildCard<クラス名>();` を足す

オンラインで遊ぶ場合は全員が同じバージョンのMODを入れる。
ゲーム本体や他MODのDLLはコミットしない。
