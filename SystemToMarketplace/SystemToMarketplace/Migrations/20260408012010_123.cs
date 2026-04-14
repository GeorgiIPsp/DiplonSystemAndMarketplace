using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SystemToMarketplace.Migrations
{
    /// <inheritdoc />
    public partial class _123 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Byer",
                columns: table => new
                {
                    email = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    password = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    first_name = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    last_name = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    patronomyc = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    phone = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    personal_discount = table.Column<decimal>(type: "decimal(5,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Byer__AB6E61656A1AE922", x => x.email);
                });

            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    category_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Category__D54EE9B4E8F948E9", x => x.category_id);
                });

            migrationBuilder.CreateTable(
                name: "Category_Attribute",
                columns: table => new
                {
                    attribute_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name_attribute = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    unit = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    data_type = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Category__9090C9BB494EA7D5", x => x.attribute_id);
                });

            migrationBuilder.CreateTable(
                name: "Dictionary_Status_History",
                columns: table => new
                {
                    dictionary_status_history_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    status_name = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Dictiona__8854329F6153355E", x => x.dictionary_status_history_id);
                });

            migrationBuilder.CreateTable(
                name: "Discount",
                columns: table => new
                {
                    discount_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name_discount = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    discount_amount = table.Column<decimal>(type: "decimal(5,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Discount__BDBE9EF9002D23CD", x => x.discount_id);
                });

            migrationBuilder.CreateTable(
                name: "Role_Employee",
                columns: table => new
                {
                    role_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    role_name = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Role_Emp__760965CCAB425F47", x => x.role_id);
                });

            migrationBuilder.CreateTable(
                name: "Seller",
                columns: table => new
                {
                    seller_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    email = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    password = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    first_name = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    last_name = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    patronomcy = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    phone = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    is_active = table.Column<bool>(type: "bit", nullable: true),
                    company_name = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Seller__780A0A97C5037D14", x => x.seller_id);
                });

            migrationBuilder.CreateTable(
                name: "Title_Description",
                columns: table => new
                {
                    description_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    title_description = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Title_De__DF380AEA8F68D246", x => x.description_id);
                });

            migrationBuilder.CreateTable(
                name: "Warehouse",
                columns: table => new
                {
                    warehouse_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    type = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    name = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Warehous__734FE6BF9EEE960E", x => x.warehouse_id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    order_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    order_date = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    total_amount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    byer_id = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Orders__46596229D980CDF0", x => x.order_id);
                    table.ForeignKey(
                        name: "FK__Orders__byer_id__693CA210",
                        column: x => x.byer_id,
                        principalTable: "Byer",
                        principalColumn: "email",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Product_Attribute_Category",
                columns: table => new
                {
                    attribute_category_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    attribute_id = table.Column<int>(type: "int", nullable: false),
                    category_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Product___96840F09A926A926", x => x.attribute_category_id);
                    table.ForeignKey(
                        name: "FK__Product_A__attri__6D0D32F4",
                        column: x => x.attribute_id,
                        principalTable: "Category_Attribute",
                        principalColumn: "attribute_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__Product_A__categ__6E01572D",
                        column: x => x.category_id,
                        principalTable: "Category",
                        principalColumn: "category_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Present_Card",
                columns: table => new
                {
                    present_card_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    seller_id = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    brand = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    is_available = table.Column<bool>(type: "bit", nullable: true),
                    images = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Present___90C86C0927EB5E59", x => x.present_card_id);
                    table.ForeignKey(
                        name: "FK__Present_C__selle__6A30C649",
                        column: x => x.seller_id,
                        principalTable: "Seller",
                        principalColumn: "seller_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Task_Completion_Status",
                columns: table => new
                {
                    status_task_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    title_status = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    DescriptionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Task_Com__136782FE701CB2D4", x => x.status_task_id);
                    table.ForeignKey(
                        name: "FK_Task_Completion_Status_Title_Description_DescriptionId",
                        column: x => x.DescriptionId,
                        principalTable: "Title_Description",
                        principalColumn: "description_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Employee_Marketplace",
                columns: table => new
                {
                    employee_marketplace_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    first_name = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    last_name = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    patronymic = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    email = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    password = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    date_created = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    role_id = table.Column<int>(type: "int", nullable: false),
                    warehouse_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Employee__8B4B7FEC666B065D", x => x.employee_marketplace_id);
                    table.ForeignKey(
                        name: "FK__Employee___role___656C112C",
                        column: x => x.role_id,
                        principalTable: "Role_Employee",
                        principalColumn: "role_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__Employee___wareh__66603565",
                        column: x => x.warehouse_id,
                        principalTable: "Warehouse",
                        principalColumn: "warehouse_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Task",
                columns: table => new
                {
                    task_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    warehouse_id = table.Column<int>(type: "int", nullable: false),
                    priority = table.Column<int>(type: "int", nullable: true, defaultValue: 1),
                    actual_hourse_work = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    DescriptionId = table.Column<int>(type: "int", nullable: true),
                    order_id = table.Column<int>(type: "int", nullable: true),
                    date_created = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Task__0492148DC1BC9E33", x => x.task_id);
                    table.ForeignKey(
                        name: "FK_Task_Title_Description_DescriptionId",
                        column: x => x.DescriptionId,
                        principalTable: "Title_Description",
                        principalColumn: "description_id");
                    table.ForeignKey(
                        name: "FK__Task__order_id__787EE5A0",
                        column: x => x.order_id,
                        principalTable: "Orders",
                        principalColumn: "order_id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK__Task__warehouse___797309D9",
                        column: x => x.warehouse_id,
                        principalTable: "Warehouse",
                        principalColumn: "warehouse_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Cart_Item",
                columns: table => new
                {
                    cart_item_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    byer_id = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    present_card_id = table.Column<int>(type: "int", nullable: false),
                    quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Cart_Ite__5D9A6C6E91195F9B", x => x.cart_item_id);
                    table.ForeignKey(
                        name: "FK__Cart_Item__byer___6383C8BA",
                        column: x => x.byer_id,
                        principalTable: "Byer",
                        principalColumn: "email",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__Cart_Item__prese__6477ECF3",
                        column: x => x.present_card_id,
                        principalTable: "Present_Card",
                        principalColumn: "present_card_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Order_Items",
                columns: table => new
                {
                    order_items_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    order_id = table.Column<int>(type: "int", nullable: false),
                    PresentCardId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Reason_cancellation = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Order_It__752915551DC86A19", x => x.order_items_id);
                    table.ForeignKey(
                        name: "FK_Order_Items_Present_Card",
                        column: x => x.PresentCardId,
                        principalTable: "Present_Card",
                        principalColumn: "present_card_id");
                    table.ForeignKey(
                        name: "FK__Order_Ite__order__68487DD7",
                        column: x => x.order_id,
                        principalTable: "Orders",
                        principalColumn: "order_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Present_Card_Discount",
                columns: table => new
                {
                    present_card_discount_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    present_card_id = table.Column<int>(type: "int", nullable: false),
                    discount_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Present___596F21942683F4BB", x => x.present_card_discount_id);
                    table.ForeignKey(
                        name: "FK__Present_C__disco__6B24EA82",
                        column: x => x.discount_id,
                        principalTable: "Discount",
                        principalColumn: "discount_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__Present_C__prese__6C190EBB",
                        column: x => x.present_card_id,
                        principalTable: "Present_Card",
                        principalColumn: "present_card_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Product_Attribute_Value",
                columns: table => new
                {
                    attribute_value_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    present_card_id = table.Column<int>(type: "int", nullable: false),
                    attribute_category_id = table.Column<int>(type: "int", nullable: false),
                    value = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Product___C817A2F69ACE0444", x => x.attribute_value_id);
                    table.ForeignKey(
                        name: "FK__Product_A__attri__6EF57B66",
                        column: x => x.attribute_category_id,
                        principalTable: "Product_Attribute_Category",
                        principalColumn: "attribute_category_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__Product_A__prese__6FE99F9F",
                        column: x => x.present_card_id,
                        principalTable: "Present_Card",
                        principalColumn: "present_card_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Product_Place",
                columns: table => new
                {
                    product_place_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    present_card_id = table.Column<int>(type: "int", nullable: false),
                    shelving = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    shelf = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    quantity = table.Column<int>(type: "int", nullable: false),
                    id_warehouse = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Product___ACBE7B92E0DABB74", x => x.product_place_id);
                    table.ForeignKey(
                        name: "FK__Product_P__id_wa__70DDC3D8",
                        column: x => x.id_warehouse,
                        principalTable: "Warehouse",
                        principalColumn: "warehouse_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__Product_P__prese__71D1E811",
                        column: x => x.present_card_id,
                        principalTable: "Present_Card",
                        principalColumn: "present_card_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Product_Price",
                columns: table => new
                {
                    product_price_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    present_card_id = table.Column<int>(type: "int", nullable: false),
                    price = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Product___DC88EB61AE9A8359", x => x.product_price_id);
                    table.ForeignKey(
                        name: "FK__Product_P__prese__72C60C4A",
                        column: x => x.present_card_id,
                        principalTable: "Present_Card",
                        principalColumn: "present_card_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table => new
                {
                    questions_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    date_created = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    questions_byer = table.Column<string>(type: "text", nullable: false),
                    answer_seller = table.Column<string>(type: "text", nullable: true),
                    byer_id = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    present_card_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Question__1CEDF9457D03BA0C", x => x.questions_id);
                    table.ForeignKey(
                        name: "FK__Questions__byer___73BA3083",
                        column: x => x.byer_id,
                        principalTable: "Byer",
                        principalColumn: "email",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__Questions__prese__74AE54BC",
                        column: x => x.present_card_id,
                        principalTable: "Present_Card",
                        principalColumn: "present_card_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Work_Log",
                columns: table => new
                {
                    work_log_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    work_date = table.Column<DateOnly>(type: "date", nullable: false),
                    hours_spent = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    quantity_task = table.Column<int>(type: "int", nullable: false),
                    user_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Work_Log__07D586E03712A43B", x => x.work_log_id);
                    table.ForeignKey(
                        name: "FK__Work_Log__user_i__7F2BE32F",
                        column: x => x.user_id,
                        principalTable: "Employee_Marketplace",
                        principalColumn: "employee_marketplace_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Task_History",
                columns: table => new
                {
                    history_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    task_id = table.Column<int>(type: "int", nullable: false),
                    status_task_id = table.Column<int>(type: "int", nullable: false),
                    employee_marketplace_id = table.Column<int>(type: "int", nullable: true),
                    seller_id = table.Column<int>(type: "int", nullable: true),
                    changed_at = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Task_His__096AA2E9F6CB882B", x => x.history_id);
                    table.ForeignKey(
                        name: "FK__Task_Hist__emplo__7B5B524B",
                        column: x => x.employee_marketplace_id,
                        principalTable: "Employee_Marketplace",
                        principalColumn: "employee_marketplace_id");
                    table.ForeignKey(
                        name: "FK__Task_Hist__selle__7C4F7684",
                        column: x => x.seller_id,
                        principalTable: "Seller",
                        principalColumn: "seller_id");
                    table.ForeignKey(
                        name: "FK__Task_Hist__statu__7D439ABD",
                        column: x => x.status_task_id,
                        principalTable: "Task_Completion_Status",
                        principalColumn: "status_task_id");
                    table.ForeignKey(
                        name: "FK__Task_Hist__task___7E37BEF6",
                        column: x => x.task_id,
                        principalTable: "Task",
                        principalColumn: "task_id");
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    reviews_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    date_created = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    estimation = table.Column<int>(type: "int", nullable: true),
                    comment_byer = table.Column<string>(type: "text", nullable: true),
                    answer_seller = table.Column<string>(type: "text", nullable: true),
                    order_items_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Reviews__B79F9E6307B31A41", x => x.reviews_id);
                    table.ForeignKey(
                        name: "FK__Reviews__order_i__75A278F5",
                        column: x => x.order_items_id,
                        principalTable: "Order_Items",
                        principalColumn: "order_items_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Status_History_Order",
                columns: table => new
                {
                    status_history_order_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    dictionary_status_history_id = table.Column<int>(type: "int", nullable: false),
                    order_items_id = table.Column<int>(type: "int", nullable: false),
                    data_edit = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Status_H__59010496194DEFEB", x => x.status_history_order_id);
                    table.ForeignKey(
                        name: "FK_Status_History_Order_Order_Items",
                        column: x => x.order_items_id,
                        principalTable: "Order_Items",
                        principalColumn: "order_items_id");
                    table.ForeignKey(
                        name: "FK__Status_Hi__dicti__76969D2E",
                        column: x => x.dictionary_status_history_id,
                        principalTable: "Dictionary_Status_History",
                        principalColumn: "dictionary_status_history_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "idx_cart_item_byer",
                table: "Cart_Item",
                column: "byer_id");

            migrationBuilder.CreateIndex(
                name: "idx_cart_item_present_card",
                table: "Cart_Item",
                column: "present_card_id");

            migrationBuilder.CreateIndex(
                name: "IX_Employee_Marketplace_role_id",
                table: "Employee_Marketplace",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "IX_Employee_Marketplace_warehouse_id",
                table: "Employee_Marketplace",
                column: "warehouse_id");

            migrationBuilder.CreateIndex(
                name: "UQ__Employee__AB6E61640CBF1D38",
                table: "Employee_Marketplace",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_order_items_cart_item",
                table: "Order_Items",
                column: "PresentCardId");

            migrationBuilder.CreateIndex(
                name: "idx_order_items_order",
                table: "Order_Items",
                column: "order_id");

            migrationBuilder.CreateIndex(
                name: "idx_orders_byer",
                table: "Orders",
                column: "byer_id");

            migrationBuilder.CreateIndex(
                name: "IX_Present_Card_seller_id",
                table: "Present_Card",
                column: "seller_id");

            migrationBuilder.CreateIndex(
                name: "IX_Present_Card_Discount_discount_id",
                table: "Present_Card_Discount",
                column: "discount_id");

            migrationBuilder.CreateIndex(
                name: "IX_Present_Card_Discount_present_card_id",
                table: "Present_Card_Discount",
                column: "present_card_id");

            migrationBuilder.CreateIndex(
                name: "IX_Product_Attribute_Category_attribute_id",
                table: "Product_Attribute_Category",
                column: "attribute_id");

            migrationBuilder.CreateIndex(
                name: "IX_Product_Attribute_Category_category_id",
                table: "Product_Attribute_Category",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "idx_product_attribute_value_present_card",
                table: "Product_Attribute_Value",
                column: "present_card_id");

            migrationBuilder.CreateIndex(
                name: "IX_Product_Attribute_Value_attribute_category_id",
                table: "Product_Attribute_Value",
                column: "attribute_category_id");

            migrationBuilder.CreateIndex(
                name: "idx_product_place_present_card",
                table: "Product_Place",
                column: "present_card_id");

            migrationBuilder.CreateIndex(
                name: "idx_product_place_warehouse",
                table: "Product_Place",
                column: "id_warehouse");

            migrationBuilder.CreateIndex(
                name: "idx_product_price_present_card",
                table: "Product_Price",
                column: "present_card_id");

            migrationBuilder.CreateIndex(
                name: "idx_questions_byer",
                table: "Questions",
                column: "byer_id");

            migrationBuilder.CreateIndex(
                name: "idx_questions_present_card",
                table: "Questions",
                column: "present_card_id");

            migrationBuilder.CreateIndex(
                name: "idx_reviews_order_items",
                table: "Reviews",
                column: "order_items_id");

            migrationBuilder.CreateIndex(
                name: "UQ__Seller__AB6E6164FEF9C980",
                table: "Seller",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Status_History_Order_dictionary_status_history_id",
                table: "Status_History_Order",
                column: "dictionary_status_history_id");

            migrationBuilder.CreateIndex(
                name: "IX_Status_History_Order_order_items_id",
                table: "Status_History_Order",
                column: "order_items_id");

            migrationBuilder.CreateIndex(
                name: "idx_task_warehouse",
                table: "Task",
                column: "warehouse_id");

            migrationBuilder.CreateIndex(
                name: "IX_Task_DescriptionId",
                table: "Task",
                column: "DescriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_Task_order_id",
                table: "Task",
                column: "order_id");

            migrationBuilder.CreateIndex(
                name: "IX_Task_Completion_Status_DescriptionId",
                table: "Task_Completion_Status",
                column: "DescriptionId");

            migrationBuilder.CreateIndex(
                name: "idx_task_history_task",
                table: "Task_History",
                column: "task_id");

            migrationBuilder.CreateIndex(
                name: "IX_Task_History_employee_marketplace_id",
                table: "Task_History",
                column: "employee_marketplace_id");

            migrationBuilder.CreateIndex(
                name: "IX_Task_History_seller_id",
                table: "Task_History",
                column: "seller_id");

            migrationBuilder.CreateIndex(
                name: "IX_Task_History_status_task_id",
                table: "Task_History",
                column: "status_task_id");

            migrationBuilder.CreateIndex(
                name: "idx_work_log_user",
                table: "Work_Log",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cart_Item");

            migrationBuilder.DropTable(
                name: "Present_Card_Discount");

            migrationBuilder.DropTable(
                name: "Product_Attribute_Value");

            migrationBuilder.DropTable(
                name: "Product_Place");

            migrationBuilder.DropTable(
                name: "Product_Price");

            migrationBuilder.DropTable(
                name: "Questions");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Status_History_Order");

            migrationBuilder.DropTable(
                name: "Task_History");

            migrationBuilder.DropTable(
                name: "Work_Log");

            migrationBuilder.DropTable(
                name: "Discount");

            migrationBuilder.DropTable(
                name: "Product_Attribute_Category");

            migrationBuilder.DropTable(
                name: "Order_Items");

            migrationBuilder.DropTable(
                name: "Dictionary_Status_History");

            migrationBuilder.DropTable(
                name: "Task_Completion_Status");

            migrationBuilder.DropTable(
                name: "Task");

            migrationBuilder.DropTable(
                name: "Employee_Marketplace");

            migrationBuilder.DropTable(
                name: "Category_Attribute");

            migrationBuilder.DropTable(
                name: "Category");

            migrationBuilder.DropTable(
                name: "Present_Card");

            migrationBuilder.DropTable(
                name: "Title_Description");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Role_Employee");

            migrationBuilder.DropTable(
                name: "Warehouse");

            migrationBuilder.DropTable(
                name: "Seller");

            migrationBuilder.DropTable(
                name: "Byer");
        }
    }
}
