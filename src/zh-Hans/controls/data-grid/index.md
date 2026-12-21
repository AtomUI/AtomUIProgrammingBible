---
title: 数据表格
---

先用三笔订单把列和行键接通，再把数据源换成按范围读取的 180 条记录。排序、筛选和翻页都可能改变行的位置。提交、取消和失败重试始终按行键找到原订单。

本章使用 AtomUI 和 DataGrid 6.4.0-preview.1、Avalonia 12.2.2 及 Ant Design。DataGrid 随桌面可选包发布，AXAML 使用 `xmlns:atom="https://atomui.net"`。基础和编辑示例沿用订单工作台的首批订单号及日期。 [接入已有项目](../../get-started/existing-application.md) · [订单样本](../../order-workbench/order-query.md)

| 读者任务 | 对应小节 |
| --- | --- |
| 接入本地集合，定义行键与首列 | [20.1 基础表格](./basic.md) |
| 配置列宽、分组表头和冻结列 | [20.2 列与表头](./columns-and-headers.md) |
| 用同一查询描述排序、过滤和分组 | [20.3 查询](./query.md) |
| 用键盘导航并区分当前单元格和行选择 | [20.4 选择与导航](./selection-and-navigation.md) |
| 提交或取消编辑，保留失败草稿 | [20.5 行编辑](./row-editing.md) |
| 打开行详情并调整数据源中的行顺序 | [20.6 行详情与顺序](./row-details-and-order.md) |
| 按视口范围请求数据并检查迟到响应 | [20.7 远端数据源](./remote-source.md) |
| 定制表头、单元格和模板列 | [20.8 表格外观](./appearance.md) |
