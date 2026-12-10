using System.Runtime.CompilerServices;

namespace ConversationUI;

internal static class DemoReplySource
{
    public const string AttachmentName = "发货复核清单.txt";
    public static Uri SourceUri { get; } = new(
        "https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/src/zh-Hans/get-started/first-application.md");

    public static async IAsyncEnumerable<string> ReadAsync(
        string sessionTitle, ReplyRequest request, bool retry,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var lead = $"已带入 {request.History.Count} 轮本会话记录。";
        if (request.Attachment is not null)
        {
            lead += $" 本次附有「{request.Attachment}」。";
        }

        string[] sections = sessionTitle == "发货复核"
            ? ["收件信息\n确认联系人、电话号码和收货地址。把现场核对到的差异写在发货备注里。",
               "货品数量\n按订单 ORD-1001 清点办公耗材，共 3 箱。核对外箱标签和箱内货品后登记实点数量。",
               "承运运单\n将承运商单号与订单逐项比对。运单待确认时，保留待发货状态。",
               "交接记录\n将核对人、复核时间和待确认项补入交接记录，便于下一班继续处理。"]
            : ["盘点范围\n先核对包装区和待出库区的实存数量。",
               "账实差异\n将待复点的品项和库位一起记录，保留首次清点结果。",
               "复点确认\n复点完成后登记差异原因和调整依据，再关闭盘点任务。",
               "交接记录\n汇总已核对数、待复点数和复核人。"];

        await Task.Delay(420, cancellationToken);
        yield return lead;

        for (var index = 0; index < sections.Length; index++)
        {
            await Task.Delay(800, cancellationToken);
            if (index == 1 && !retry && request.Prompt.Contains("模拟失败", StringComparison.Ordinal))
            {
                throw new DemoReplyException("样本流已中断，可以重试。");
            }

            yield return "\n\n" + sections[index];
        }
    }
}

internal sealed class DemoReplyException(string message) : Exception(message);
