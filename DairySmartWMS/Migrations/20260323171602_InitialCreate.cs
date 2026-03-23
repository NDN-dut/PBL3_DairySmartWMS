using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DairySmartWMS.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MST_EMPLOYEE",
                columns: table => new
                {
                    EmpID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MST_EMPLOYEE", x => x.EmpID);
                });

            migrationBuilder.CreateTable(
                name: "MST_LOCATION",
                columns: table => new
                {
                    LocID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BinCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ZoneType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CoordX = table.Column<int>(type: "int", nullable: false),
                    CoordY = table.Column<int>(type: "int", nullable: false),
                    IsOccupied = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MST_LOCATION", x => x.LocID);
                });

            migrationBuilder.CreateTable(
                name: "MST_PARTNER",
                columns: table => new
                {
                    PartnerID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MST_PARTNER", x => x.PartnerID);
                });

            migrationBuilder.CreateTable(
                name: "MST_PRODUCT",
                columns: table => new
                {
                    ProductID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SKU = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StorageReq = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MinStock = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MST_PRODUCT", x => x.ProductID);
                });

            migrationBuilder.CreateTable(
                name: "SYS_LOG",
                columns: table => new
                {
                    LogID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TableName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RecordID = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Action = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EmpID = table.Column<int>(type: "int", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SYS_LOG", x => x.LogID);
                    table.ForeignKey(
                        name: "FK_SYS_LOG_MST_EMPLOYEE_EmpID",
                        column: x => x.EmpID,
                        principalTable: "MST_EMPLOYEE",
                        principalColumn: "EmpID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "INB_PO_HEADER",
                columns: table => new
                {
                    PO_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartnerID = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_INB_PO_HEADER", x => x.PO_ID);
                    table.ForeignKey(
                        name: "FK_INB_PO_HEADER_MST_PARTNER_PartnerID",
                        column: x => x.PartnerID,
                        principalTable: "MST_PARTNER",
                        principalColumn: "PartnerID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OUT_SO_HEADER",
                columns: table => new
                {
                    SO_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerID = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OUT_SO_HEADER", x => x.SO_ID);
                    table.ForeignKey(
                        name: "FK_OUT_SO_HEADER_MST_PARTNER_CustomerID",
                        column: x => x.CustomerID,
                        principalTable: "MST_PARTNER",
                        principalColumn: "PartnerID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "INV_BATCH",
                columns: table => new
                {
                    BatchID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductID = table.Column<int>(type: "int", nullable: false),
                    BatchNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MfgDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SupplierID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_INV_BATCH", x => x.BatchID);
                    table.ForeignKey(
                        name: "FK_INV_BATCH_MST_PARTNER_SupplierID",
                        column: x => x.SupplierID,
                        principalTable: "MST_PARTNER",
                        principalColumn: "PartnerID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_INV_BATCH_MST_PRODUCT_ProductID",
                        column: x => x.ProductID,
                        principalTable: "MST_PRODUCT",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OUT_RMA",
                columns: table => new
                {
                    RMA_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Original_SO_ID = table.Column<int>(type: "int", nullable: false),
                    ProductID = table.Column<int>(type: "int", nullable: false),
                    Qty = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Action = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OUT_RMA", x => x.RMA_ID);
                    table.ForeignKey(
                        name: "FK_OUT_RMA_MST_PRODUCT_ProductID",
                        column: x => x.ProductID,
                        principalTable: "MST_PRODUCT",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OUT_TASK",
                columns: table => new
                {
                    TaskID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RefID = table.Column<int>(type: "int", nullable: false),
                    ProductID = table.Column<int>(type: "int", nullable: false),
                    FromLoc = table.Column<int>(type: "int", nullable: false),
                    ToLoc = table.Column<int>(type: "int", nullable: false),
                    Qty = table.Column<int>(type: "int", nullable: false),
                    EmpID = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OUT_TASK", x => x.TaskID);
                    table.ForeignKey(
                        name: "FK_OUT_TASK_MST_EMPLOYEE_EmpID",
                        column: x => x.EmpID,
                        principalTable: "MST_EMPLOYEE",
                        principalColumn: "EmpID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OUT_TASK_MST_PRODUCT_ProductID",
                        column: x => x.ProductID,
                        principalTable: "MST_PRODUCT",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "INB_PO_DETAIL",
                columns: table => new
                {
                    PO_ID = table.Column<int>(type: "int", nullable: false),
                    ProductID = table.Column<int>(type: "int", nullable: false),
                    QtyOrdered = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_INB_PO_DETAIL", x => new { x.PO_ID, x.ProductID });
                    table.ForeignKey(
                        name: "FK_INB_PO_DETAIL_INB_PO_HEADER_PO_ID",
                        column: x => x.PO_ID,
                        principalTable: "INB_PO_HEADER",
                        principalColumn: "PO_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_INB_PO_DETAIL_MST_PRODUCT_ProductID",
                        column: x => x.ProductID,
                        principalTable: "MST_PRODUCT",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "INB_RECEIPT",
                columns: table => new
                {
                    ReceiptID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PO_ID = table.Column<int>(type: "int", nullable: false),
                    EmpID = table.Column<int>(type: "int", nullable: false),
                    ReceiptDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    QC_Result = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_INB_RECEIPT", x => x.ReceiptID);
                    table.ForeignKey(
                        name: "FK_INB_RECEIPT_INB_PO_HEADER_PO_ID",
                        column: x => x.PO_ID,
                        principalTable: "INB_PO_HEADER",
                        principalColumn: "PO_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_INB_RECEIPT_MST_EMPLOYEE_EmpID",
                        column: x => x.EmpID,
                        principalTable: "MST_EMPLOYEE",
                        principalColumn: "EmpID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OUT_SO_DETAIL",
                columns: table => new
                {
                    SO_ID = table.Column<int>(type: "int", nullable: false),
                    ProductID = table.Column<int>(type: "int", nullable: false),
                    QtyOrdered = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OUT_SO_DETAIL", x => new { x.SO_ID, x.ProductID });
                    table.ForeignKey(
                        name: "FK_OUT_SO_DETAIL_MST_PRODUCT_ProductID",
                        column: x => x.ProductID,
                        principalTable: "MST_PRODUCT",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OUT_SO_DETAIL_OUT_SO_HEADER_SO_ID",
                        column: x => x.SO_ID,
                        principalTable: "OUT_SO_HEADER",
                        principalColumn: "SO_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "INV_STOCK",
                columns: table => new
                {
                    StockID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocID = table.Column<int>(type: "int", nullable: false),
                    BatchID = table.Column<int>(type: "int", nullable: false),
                    QtyOnHand = table.Column<int>(type: "int", nullable: false),
                    QtyAllocated = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_INV_STOCK", x => x.StockID);
                    table.ForeignKey(
                        name: "FK_INV_STOCK_INV_BATCH_BatchID",
                        column: x => x.BatchID,
                        principalTable: "INV_BATCH",
                        principalColumn: "BatchID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_INV_STOCK_MST_LOCATION_LocID",
                        column: x => x.LocID,
                        principalTable: "MST_LOCATION",
                        principalColumn: "LocID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "MST_LOCATION",
                columns: new[] { "LocID", "BinCode", "CoordX", "CoordY", "IsOccupied", "ZoneType" },
                values: new object[,]
                {
                    { 1, "A-01", 0, 0, false, "AMBIENT" },
                    { 2, "B-01", 10, 0, false, "CHILLED" },
                    { 3, "C-01", 20, 0, false, "FROZEN" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_INB_PO_DETAIL_ProductID",
                table: "INB_PO_DETAIL",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_INB_PO_HEADER_PartnerID",
                table: "INB_PO_HEADER",
                column: "PartnerID");

            migrationBuilder.CreateIndex(
                name: "IX_INB_RECEIPT_EmpID",
                table: "INB_RECEIPT",
                column: "EmpID");

            migrationBuilder.CreateIndex(
                name: "IX_INB_RECEIPT_PO_ID",
                table: "INB_RECEIPT",
                column: "PO_ID");

            migrationBuilder.CreateIndex(
                name: "IX_INV_BATCH_ExpDate",
                table: "INV_BATCH",
                column: "ExpDate");

            migrationBuilder.CreateIndex(
                name: "IX_INV_BATCH_ProductID_ExpDate",
                table: "INV_BATCH",
                columns: new[] { "ProductID", "ExpDate" });

            migrationBuilder.CreateIndex(
                name: "IX_INV_BATCH_SupplierID",
                table: "INV_BATCH",
                column: "SupplierID");

            migrationBuilder.CreateIndex(
                name: "IX_INV_STOCK_BatchID",
                table: "INV_STOCK",
                column: "BatchID");

            migrationBuilder.CreateIndex(
                name: "IX_INV_STOCK_LocID",
                table: "INV_STOCK",
                column: "LocID");

            migrationBuilder.CreateIndex(
                name: "IX_MST_LOCATION_BinCode",
                table: "MST_LOCATION",
                column: "BinCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MST_PRODUCT_SKU",
                table: "MST_PRODUCT",
                column: "SKU",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OUT_RMA_ProductID",
                table: "OUT_RMA",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_OUT_SO_DETAIL_ProductID",
                table: "OUT_SO_DETAIL",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_OUT_SO_HEADER_CustomerID",
                table: "OUT_SO_HEADER",
                column: "CustomerID");

            migrationBuilder.CreateIndex(
                name: "IX_OUT_TASK_EmpID",
                table: "OUT_TASK",
                column: "EmpID");

            migrationBuilder.CreateIndex(
                name: "IX_OUT_TASK_ProductID",
                table: "OUT_TASK",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_SYS_LOG_EmpID",
                table: "SYS_LOG",
                column: "EmpID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "INB_PO_DETAIL");

            migrationBuilder.DropTable(
                name: "INB_RECEIPT");

            migrationBuilder.DropTable(
                name: "INV_STOCK");

            migrationBuilder.DropTable(
                name: "OUT_RMA");

            migrationBuilder.DropTable(
                name: "OUT_SO_DETAIL");

            migrationBuilder.DropTable(
                name: "OUT_TASK");

            migrationBuilder.DropTable(
                name: "SYS_LOG");

            migrationBuilder.DropTable(
                name: "INB_PO_HEADER");

            migrationBuilder.DropTable(
                name: "INV_BATCH");

            migrationBuilder.DropTable(
                name: "MST_LOCATION");

            migrationBuilder.DropTable(
                name: "OUT_SO_HEADER");

            migrationBuilder.DropTable(
                name: "MST_EMPLOYEE");

            migrationBuilder.DropTable(
                name: "MST_PRODUCT");

            migrationBuilder.DropTable(
                name: "MST_PARTNER");
        }
    }
}
