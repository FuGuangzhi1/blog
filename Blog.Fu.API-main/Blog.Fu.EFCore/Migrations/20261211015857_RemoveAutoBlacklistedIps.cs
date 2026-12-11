using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blog.Fu.EFCore.Migrations
{
    /// <inheritdoc />
    public partial class RemoveAutoBlacklistedIps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 新增人：fgz
            // 新增时间：2026-12-11 10:40
            // 新增内容：旧版 CurrentLimiting 会把超过阈值的 IP 自动写入 ManagementIP（Remark=拉黑的IP），
            //           导致本机 ::1/127.0.0.1 永久 429。删除这类历史自动拉黑记录，保留管理员手工维护的黑名单。
            migrationBuilder.Sql("DELETE FROM ManagementIP WHERE Remark = '拉黑的IP';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // 无法恢复被清理的自动拉黑记录；该迁移只做安全清理。
        }
    }
}
