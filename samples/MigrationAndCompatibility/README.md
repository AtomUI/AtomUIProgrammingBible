# 第 36 章 · 迁移与兼容性

`Before` 使用 AtomUI 6.2.15 与 Avalonia 12.1.6；`After` 使用 AtomUI 6.4.0-preview.1 与 Avalonia 12.2.2。两个工程共用 `Shared/` 的订单窗口。旧草稿保存 `algorithms`，新版草稿分别保存明暗和密度。

在本目录生成 macOS arm64 自包含产物，并复制一份订单数据开始验证。

```sh
dotnet publish Before -c Release -r osx-arm64 --self-contained true \
  -p:RuntimeFrameworkVersion=10.0.14 -o ../artifacts/migration/osx-arm64/Before
dotnet publish After -c Release -r osx-arm64 --self-contained true \
  -p:RuntimeFrameworkVersion=10.0.14 -o ../artifacts/migration/osx-arm64/After
publish_root=$(cd ../artifacts/migration/osx-arm64 && pwd)
before="$publish_root/Before/Workbench.Migration.Before"
after="$publish_root/After/Workbench.Migration.After"
run_dir=$(mktemp -d "$publish_root/draft-run.XXXXXXXX")
cp Fixtures/draft-v1.json "$run_dir/draft-v1.json"
"$before" "$run_dir/draft-v1.json"
```

旧窗口显示 `Dark / Compact`。将名称改为「办公耗材（基线）」并保存后关闭。备份 v1，再运行转换、保存、重启和回退。

```sh
cp "$run_dir/draft-v1.json" "$run_dir/backup-v1.json"
"$after" --migrate "$run_dir/draft-v1.json" "$run_dir/draft-v2.json"
"$after" "$run_dir/draft-v2.json"
# 将名称改为「办公耗材（升级后）」并保存，关闭后重新启动以复查文件读回。
"$after" "$run_dir/draft-v2.json"
cp "$run_dir/backup-v1.json" "$run_dir/rollback-v1.json"
"$before" "$run_dir/rollback-v1.json"
```

回退应用应读到「办公耗材（基线）」并可继续保存。新版草稿和旧版备份分开保留。
