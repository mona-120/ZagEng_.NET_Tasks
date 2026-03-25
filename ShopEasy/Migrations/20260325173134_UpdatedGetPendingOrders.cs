using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopEasy.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedGetPendingOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var PendingOrders = @"Create Procedure shop.GetPendingOrders
                                   As Begin 
                                        Select * from shop.Orders Where Status = 'Pending'
                                  End";
            migrationBuilder.Sql(PendingOrders);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("Drop Procedure shop.GetPendingOrders");
        }
    }
}
