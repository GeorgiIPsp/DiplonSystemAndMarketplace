using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Marketplace.Migrations
{
    /// <inheritdoc />
    public partial class new1123 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__Cart_Item__byer___34C8D9D1",
                table: "Cart_Item");

            migrationBuilder.DropForeignKey(
                name: "FK__Cart_Item__prese__35BCFE0A",
                table: "Cart_Item");

            migrationBuilder.DropForeignKey(
                name: "FK__Employee___role___6C190EBB",
                table: "Employee_Marketplace");

            migrationBuilder.DropForeignKey(
                name: "FK__Employee___wareh__6D0D32F4",
                table: "Employee_Marketplace");

            migrationBuilder.DropForeignKey(
                name: "FK__Order_Ite__cart___3E52440B",
                table: "Order_Items");

            migrationBuilder.DropForeignKey(
                name: "FK__Order_Ite__order__3D5E1FD2",
                table: "Order_Items");

            migrationBuilder.DropForeignKey(
                name: "FK__Orders__byer_id__398D8EEE",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK__Present_C__selle__30F848ED",
                table: "Present_Card");

            migrationBuilder.DropForeignKey(
                name: "FK__Present_C__disco__5EBF139D",
                table: "Present_Card_Discount");

            migrationBuilder.DropForeignKey(
                name: "FK__Present_C__prese__5DCAEF64",
                table: "Present_Card_Discount");

            migrationBuilder.DropForeignKey(
                name: "FK__Product_A__attri__5629CD9C",
                table: "Product_Attribute_Category");

            migrationBuilder.DropForeignKey(
                name: "FK__Product_A__categ__571DF1D5",
                table: "Product_Attribute_Category");

            migrationBuilder.DropForeignKey(
                name: "FK__Product_A__attri__5AEE82B9",
                table: "Product_Attribute_Value");

            migrationBuilder.DropForeignKey(
                name: "FK__Product_A__prese__59FA5E80",
                table: "Product_Attribute_Value");

            migrationBuilder.DropForeignKey(
                name: "FK__Product_P__id_wa__4E88ABD4",
                table: "Product_Place");

            migrationBuilder.DropForeignKey(
                name: "FK__Product_P__prese__4D94879B",
                table: "Product_Place");

            migrationBuilder.DropForeignKey(
                name: "FK__Product_P__prese__5165187F",
                table: "Product_Price");

            migrationBuilder.DropForeignKey(
                name: "FK__Questions__byer___4222D4EF",
                table: "Questions");

            migrationBuilder.DropForeignKey(
                name: "FK__Questions__prese__4316F928",
                table: "Questions");

            migrationBuilder.DropForeignKey(
                name: "FK__Reviews__order_i__47DBAE45",
                table: "Reviews");

            migrationBuilder.DropForeignKey(
                name: "FK__Status_Hi__dicti__6477ECF3",
                table: "Status_History_Order");

            migrationBuilder.DropForeignKey(
                name: "FK__Status_Hi__order__656C112C",
                table: "Status_History_Order");

            migrationBuilder.DropForeignKey(
                name: "FK__Task__order_id__72C60C4A",
                table: "Task");

            migrationBuilder.DropForeignKey(
                name: "FK__Task__warehouse___71D1E811",
                table: "Task");

            migrationBuilder.DropForeignKey(
                name: "FK__Task_Comp__descr__778AC167",
                table: "Task_Completion_Status");

            migrationBuilder.DropForeignKey(
                name: "FK__Task_Hist__emplo__7D439ABD",
                table: "Task_History");

            migrationBuilder.DropForeignKey(
                name: "FK__Task_Hist__selle__7E37BEF6",
                table: "Task_History");

            migrationBuilder.DropForeignKey(
                name: "FK__Task_Hist__statu__7C4F7684",
                table: "Task_History");

            migrationBuilder.DropForeignKey(
                name: "FK__Task_Hist__task___7B5B524B",
                table: "Task_History");

            migrationBuilder.DropForeignKey(
                name: "FK__Work_Log__user_i__01142BA1",
                table: "Work_Log");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Work_Log__07D586E060443EFB",
                table: "Work_Log");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Warehous__734FE6BF333CEF35",
                table: "Warehouse");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Title_De__DF380AEAC8BA0D1E",
                table: "Title_Description");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Task_His__096AA2E96CE7B7F1",
                table: "Task_History");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Task_Com__136782FEDD5D1E74",
                table: "Task_Completion_Status");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Task__0492148D7DC5FAC5",
                table: "Task");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Status_H__590104963D1224D0",
                table: "Status_History_Order");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Seller__780A0A971AAA325E",
                table: "Seller");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Role_Emp__760965CC9818613B",
                table: "Role_Employee");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Reviews__B79F9E637A1D570D",
                table: "Reviews");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Question__1CEDF945C670721A",
                table: "Questions");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Product___DC88EB6124B54353",
                table: "Product_Price");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Product___ACBE7B9228D8683E",
                table: "Product_Place");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Product___C817A2F67DE5D486",
                table: "Product_Attribute_Value");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Product___96840F0902BBDD03",
                table: "Product_Attribute_Category");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Present___596F219407898A2B",
                table: "Present_Card_Discount");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Present___90C86C0981B7F26F",
                table: "Present_Card");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Orders__46596229337C0B2B",
                table: "Orders");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Order_It__75291555E7EECF2E",
                table: "Order_Items");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Employee__8B4B7FEC258D0579",
                table: "Employee_Marketplace");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Discount__BDBE9EF934361D44",
                table: "Discount");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Dictiona__8854329F7829D25C",
                table: "Dictionary_Status_History");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Category__9090C9BBE7C2E2A0",
                table: "Category_Attribute");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Category__D54EE9B4B18B23A8",
                table: "Category");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Cart_Ite__5D9A6C6EA416E360",
                table: "Cart_Item");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Byer__AB6E6165AFF11B40",
                table: "Byer");

            migrationBuilder.RenameIndex(
                name: "UQ__Seller__AB6E6164265A6AD6",
                table: "Seller",
                newName: "UQ__Seller__AB6E6164FEF9C980");

            migrationBuilder.RenameColumn(
                name: "count",
                table: "Order_Items",
                newName: "order_items_id");

            migrationBuilder.RenameColumn(
                name: "cart_item_id",
                table: "Order_Items",
                newName: "PresentCardId");

            migrationBuilder.RenameIndex(
                name: "UQ__Employee__AB6E616422E60F52",
                table: "Employee_Marketplace",
                newName: "UQ__Employee__AB6E61640CBF1D38");

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "Byer",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Work_Log__07D586E03712A43B",
                table: "Work_Log",
                column: "work_log_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Warehous__734FE6BF9EEE960E",
                table: "Warehouse",
                column: "warehouse_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Title_De__DF380AEA8F68D246",
                table: "Title_Description",
                column: "description_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Task_His__096AA2E9F6CB882B",
                table: "Task_History",
                column: "history_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Task_Com__136782FE701CB2D4",
                table: "Task_Completion_Status",
                column: "status_task_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Task__0492148DC1BC9E33",
                table: "Task",
                column: "task_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Status_H__59010496194DEFEB",
                table: "Status_History_Order",
                column: "status_history_order_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Seller__780A0A97C5037D14",
                table: "Seller",
                column: "seller_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Role_Emp__760965CCAB425F47",
                table: "Role_Employee",
                column: "role_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Reviews__B79F9E6307B31A41",
                table: "Reviews",
                column: "reviews_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Question__1CEDF9457D03BA0C",
                table: "Questions",
                column: "questions_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Product___DC88EB61AE9A8359",
                table: "Product_Price",
                column: "product_price_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Product___ACBE7B92E0DABB74",
                table: "Product_Place",
                column: "product_place_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Product___C817A2F69ACE0444",
                table: "Product_Attribute_Value",
                column: "attribute_value_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Product___96840F09A926A926",
                table: "Product_Attribute_Category",
                column: "attribute_category_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Present___596F21942683F4BB",
                table: "Present_Card_Discount",
                column: "present_card_discount_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Present___90C86C0927EB5E59",
                table: "Present_Card",
                column: "present_card_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Orders__46596229D980CDF0",
                table: "Orders",
                column: "order_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Order_It__752915551DC86A19",
                table: "Order_Items",
                column: "order_items_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Employee__8B4B7FEC666B065D",
                table: "Employee_Marketplace",
                column: "employee_marketplace_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Discount__BDBE9EF9002D23CD",
                table: "Discount",
                column: "discount_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Dictiona__8854329F6153355E",
                table: "Dictionary_Status_History",
                column: "dictionary_status_history_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Category__9090C9BB494EA7D5",
                table: "Category_Attribute",
                column: "attribute_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Category__D54EE9B4E8F948E9",
                table: "Category",
                column: "category_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Cart_Ite__5D9A6C6E91195F9B",
                table: "Cart_Item",
                column: "cart_item_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Byer__AB6E61656A1AE922",
                table: "Byer",
                column: "email");

            migrationBuilder.AddForeignKey(
                name: "FK__Cart_Item__byer___6383C8BA",
                table: "Cart_Item",
                column: "byer_id",
                principalTable: "Byer",
                principalColumn: "email",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Cart_Item__prese__6477ECF3",
                table: "Cart_Item",
                column: "present_card_id",
                principalTable: "Present_Card",
                principalColumn: "present_card_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Employee___role___656C112C",
                table: "Employee_Marketplace",
                column: "role_id",
                principalTable: "Role_Employee",
                principalColumn: "role_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Employee___wareh__66603565",
                table: "Employee_Marketplace",
                column: "warehouse_id",
                principalTable: "Warehouse",
                principalColumn: "warehouse_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Order_Items_Present_Card",
                table: "Order_Items",
                column: "PresentCardId",
                principalTable: "Present_Card",
                principalColumn: "present_card_id");

            migrationBuilder.AddForeignKey(
                name: "FK__Order_Ite__order__68487DD7",
                table: "Order_Items",
                column: "order_id",
                principalTable: "Orders",
                principalColumn: "order_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Orders__byer_id__693CA210",
                table: "Orders",
                column: "byer_id",
                principalTable: "Byer",
                principalColumn: "email",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Present_C__selle__6A30C649",
                table: "Present_Card",
                column: "seller_id",
                principalTable: "Seller",
                principalColumn: "seller_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Present_C__disco__6B24EA82",
                table: "Present_Card_Discount",
                column: "discount_id",
                principalTable: "Discount",
                principalColumn: "discount_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Present_C__prese__6C190EBB",
                table: "Present_Card_Discount",
                column: "present_card_id",
                principalTable: "Present_Card",
                principalColumn: "present_card_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Product_A__attri__6D0D32F4",
                table: "Product_Attribute_Category",
                column: "attribute_id",
                principalTable: "Category_Attribute",
                principalColumn: "attribute_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Product_A__categ__6E01572D",
                table: "Product_Attribute_Category",
                column: "category_id",
                principalTable: "Category",
                principalColumn: "category_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Product_A__attri__6EF57B66",
                table: "Product_Attribute_Value",
                column: "attribute_category_id",
                principalTable: "Product_Attribute_Category",
                principalColumn: "attribute_category_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Product_A__prese__6FE99F9F",
                table: "Product_Attribute_Value",
                column: "present_card_id",
                principalTable: "Present_Card",
                principalColumn: "present_card_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Product_P__id_wa__70DDC3D8",
                table: "Product_Place",
                column: "id_warehouse",
                principalTable: "Warehouse",
                principalColumn: "warehouse_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Product_P__prese__71D1E811",
                table: "Product_Place",
                column: "present_card_id",
                principalTable: "Present_Card",
                principalColumn: "present_card_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Product_P__prese__72C60C4A",
                table: "Product_Price",
                column: "present_card_id",
                principalTable: "Present_Card",
                principalColumn: "present_card_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Questions__byer___73BA3083",
                table: "Questions",
                column: "byer_id",
                principalTable: "Byer",
                principalColumn: "email",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Questions__prese__74AE54BC",
                table: "Questions",
                column: "present_card_id",
                principalTable: "Present_Card",
                principalColumn: "present_card_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Reviews__order_i__75A278F5",
                table: "Reviews",
                column: "order_items_id",
                principalTable: "Order_Items",
                principalColumn: "order_items_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Status_Hi__dicti__76969D2E",
                table: "Status_History_Order",
                column: "dictionary_status_history_id",
                principalTable: "Dictionary_Status_History",
                principalColumn: "dictionary_status_history_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Status_Hi__order__778AC167",
                table: "Status_History_Order",
                column: "order_id",
                principalTable: "Orders",
                principalColumn: "order_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Task__order_id__787EE5A0",
                table: "Task",
                column: "order_id",
                principalTable: "Orders",
                principalColumn: "order_id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK__Task__warehouse___797309D9",
                table: "Task",
                column: "warehouse_id",
                principalTable: "Warehouse",
                principalColumn: "warehouse_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Task_Comp__descr__7A672E12",
                table: "Task_Completion_Status",
                column: "description_id",
                principalTable: "Title_Description",
                principalColumn: "description_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Task_Hist__emplo__7B5B524B",
                table: "Task_History",
                column: "employee_marketplace_id",
                principalTable: "Employee_Marketplace",
                principalColumn: "employee_marketplace_id");

            migrationBuilder.AddForeignKey(
                name: "FK__Task_Hist__selle__7C4F7684",
                table: "Task_History",
                column: "seller_id",
                principalTable: "Seller",
                principalColumn: "seller_id");

            migrationBuilder.AddForeignKey(
                name: "FK__Task_Hist__statu__7D439ABD",
                table: "Task_History",
                column: "status_task_id",
                principalTable: "Task_Completion_Status",
                principalColumn: "status_task_id");

            migrationBuilder.AddForeignKey(
                name: "FK__Task_Hist__task___7E37BEF6",
                table: "Task_History",
                column: "task_id",
                principalTable: "Task",
                principalColumn: "task_id");

            migrationBuilder.AddForeignKey(
                name: "FK__Work_Log__user_i__7F2BE32F",
                table: "Work_Log",
                column: "user_id",
                principalTable: "Employee_Marketplace",
                principalColumn: "employee_marketplace_id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__Cart_Item__byer___6383C8BA",
                table: "Cart_Item");

            migrationBuilder.DropForeignKey(
                name: "FK__Cart_Item__prese__6477ECF3",
                table: "Cart_Item");

            migrationBuilder.DropForeignKey(
                name: "FK__Employee___role___656C112C",
                table: "Employee_Marketplace");

            migrationBuilder.DropForeignKey(
                name: "FK__Employee___wareh__66603565",
                table: "Employee_Marketplace");

            migrationBuilder.DropForeignKey(
                name: "FK_Order_Items_Present_Card",
                table: "Order_Items");

            migrationBuilder.DropForeignKey(
                name: "FK__Order_Ite__order__68487DD7",
                table: "Order_Items");

            migrationBuilder.DropForeignKey(
                name: "FK__Orders__byer_id__693CA210",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK__Present_C__selle__6A30C649",
                table: "Present_Card");

            migrationBuilder.DropForeignKey(
                name: "FK__Present_C__disco__6B24EA82",
                table: "Present_Card_Discount");

            migrationBuilder.DropForeignKey(
                name: "FK__Present_C__prese__6C190EBB",
                table: "Present_Card_Discount");

            migrationBuilder.DropForeignKey(
                name: "FK__Product_A__attri__6D0D32F4",
                table: "Product_Attribute_Category");

            migrationBuilder.DropForeignKey(
                name: "FK__Product_A__categ__6E01572D",
                table: "Product_Attribute_Category");

            migrationBuilder.DropForeignKey(
                name: "FK__Product_A__attri__6EF57B66",
                table: "Product_Attribute_Value");

            migrationBuilder.DropForeignKey(
                name: "FK__Product_A__prese__6FE99F9F",
                table: "Product_Attribute_Value");

            migrationBuilder.DropForeignKey(
                name: "FK__Product_P__id_wa__70DDC3D8",
                table: "Product_Place");

            migrationBuilder.DropForeignKey(
                name: "FK__Product_P__prese__71D1E811",
                table: "Product_Place");

            migrationBuilder.DropForeignKey(
                name: "FK__Product_P__prese__72C60C4A",
                table: "Product_Price");

            migrationBuilder.DropForeignKey(
                name: "FK__Questions__byer___73BA3083",
                table: "Questions");

            migrationBuilder.DropForeignKey(
                name: "FK__Questions__prese__74AE54BC",
                table: "Questions");

            migrationBuilder.DropForeignKey(
                name: "FK__Reviews__order_i__75A278F5",
                table: "Reviews");

            migrationBuilder.DropForeignKey(
                name: "FK__Status_Hi__dicti__76969D2E",
                table: "Status_History_Order");

            migrationBuilder.DropForeignKey(
                name: "FK__Status_Hi__order__778AC167",
                table: "Status_History_Order");

            migrationBuilder.DropForeignKey(
                name: "FK__Task__order_id__787EE5A0",
                table: "Task");

            migrationBuilder.DropForeignKey(
                name: "FK__Task__warehouse___797309D9",
                table: "Task");

            migrationBuilder.DropForeignKey(
                name: "FK__Task_Comp__descr__7A672E12",
                table: "Task_Completion_Status");

            migrationBuilder.DropForeignKey(
                name: "FK__Task_Hist__emplo__7B5B524B",
                table: "Task_History");

            migrationBuilder.DropForeignKey(
                name: "FK__Task_Hist__selle__7C4F7684",
                table: "Task_History");

            migrationBuilder.DropForeignKey(
                name: "FK__Task_Hist__statu__7D439ABD",
                table: "Task_History");

            migrationBuilder.DropForeignKey(
                name: "FK__Task_Hist__task___7E37BEF6",
                table: "Task_History");

            migrationBuilder.DropForeignKey(
                name: "FK__Work_Log__user_i__7F2BE32F",
                table: "Work_Log");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Work_Log__07D586E03712A43B",
                table: "Work_Log");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Warehous__734FE6BF9EEE960E",
                table: "Warehouse");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Title_De__DF380AEA8F68D246",
                table: "Title_Description");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Task_His__096AA2E9F6CB882B",
                table: "Task_History");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Task_Com__136782FE701CB2D4",
                table: "Task_Completion_Status");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Task__0492148DC1BC9E33",
                table: "Task");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Status_H__59010496194DEFEB",
                table: "Status_History_Order");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Seller__780A0A97C5037D14",
                table: "Seller");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Role_Emp__760965CCAB425F47",
                table: "Role_Employee");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Reviews__B79F9E6307B31A41",
                table: "Reviews");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Question__1CEDF9457D03BA0C",
                table: "Questions");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Product___DC88EB61AE9A8359",
                table: "Product_Price");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Product___ACBE7B92E0DABB74",
                table: "Product_Place");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Product___C817A2F69ACE0444",
                table: "Product_Attribute_Value");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Product___96840F09A926A926",
                table: "Product_Attribute_Category");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Present___596F21942683F4BB",
                table: "Present_Card_Discount");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Present___90C86C0927EB5E59",
                table: "Present_Card");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Orders__46596229D980CDF0",
                table: "Orders");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Order_It__752915551DC86A19",
                table: "Order_Items");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Employee__8B4B7FEC666B065D",
                table: "Employee_Marketplace");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Discount__BDBE9EF9002D23CD",
                table: "Discount");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Dictiona__8854329F6153355E",
                table: "Dictionary_Status_History");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Category__9090C9BB494EA7D5",
                table: "Category_Attribute");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Category__D54EE9B4E8F948E9",
                table: "Category");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Cart_Ite__5D9A6C6E91195F9B",
                table: "Cart_Item");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Byer__AB6E61656A1AE922",
                table: "Byer");

            migrationBuilder.RenameIndex(
                name: "UQ__Seller__AB6E6164FEF9C980",
                table: "Seller",
                newName: "UQ__Seller__AB6E6164265A6AD6");

            migrationBuilder.RenameColumn(
                name: "order_items_id",
                table: "Order_Items",
                newName: "count");

            migrationBuilder.RenameColumn(
                name: "PresentCardId",
                table: "Order_Items",
                newName: "cart_item_id");

            migrationBuilder.RenameIndex(
                name: "UQ__Employee__AB6E61640CBF1D38",
                table: "Employee_Marketplace",
                newName: "UQ__Employee__AB6E616422E60F52");

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "Byer",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK__Work_Log__07D586E060443EFB",
                table: "Work_Log",
                column: "work_log_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Warehous__734FE6BF333CEF35",
                table: "Warehouse",
                column: "warehouse_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Title_De__DF380AEAC8BA0D1E",
                table: "Title_Description",
                column: "description_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Task_His__096AA2E96CE7B7F1",
                table: "Task_History",
                column: "history_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Task_Com__136782FEDD5D1E74",
                table: "Task_Completion_Status",
                column: "status_task_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Task__0492148D7DC5FAC5",
                table: "Task",
                column: "task_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Status_H__590104963D1224D0",
                table: "Status_History_Order",
                column: "status_history_order_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Seller__780A0A971AAA325E",
                table: "Seller",
                column: "seller_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Role_Emp__760965CC9818613B",
                table: "Role_Employee",
                column: "role_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Reviews__B79F9E637A1D570D",
                table: "Reviews",
                column: "reviews_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Question__1CEDF945C670721A",
                table: "Questions",
                column: "questions_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Product___DC88EB6124B54353",
                table: "Product_Price",
                column: "product_price_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Product___ACBE7B9228D8683E",
                table: "Product_Place",
                column: "product_place_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Product___C817A2F67DE5D486",
                table: "Product_Attribute_Value",
                column: "attribute_value_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Product___96840F0902BBDD03",
                table: "Product_Attribute_Category",
                column: "attribute_category_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Present___596F219407898A2B",
                table: "Present_Card_Discount",
                column: "present_card_discount_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Present___90C86C0981B7F26F",
                table: "Present_Card",
                column: "present_card_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Orders__46596229337C0B2B",
                table: "Orders",
                column: "order_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Order_It__75291555E7EECF2E",
                table: "Order_Items",
                column: "count");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Employee__8B4B7FEC258D0579",
                table: "Employee_Marketplace",
                column: "employee_marketplace_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Discount__BDBE9EF934361D44",
                table: "Discount",
                column: "discount_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Dictiona__8854329F7829D25C",
                table: "Dictionary_Status_History",
                column: "dictionary_status_history_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Category__9090C9BBE7C2E2A0",
                table: "Category_Attribute",
                column: "attribute_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Category__D54EE9B4B18B23A8",
                table: "Category",
                column: "category_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Cart_Ite__5D9A6C6EA416E360",
                table: "Cart_Item",
                column: "cart_item_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Byer__AB6E6165AFF11B40",
                table: "Byer",
                column: "email");

            migrationBuilder.AddForeignKey(
                name: "FK__Cart_Item__byer___34C8D9D1",
                table: "Cart_Item",
                column: "byer_id",
                principalTable: "Byer",
                principalColumn: "email",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Cart_Item__prese__35BCFE0A",
                table: "Cart_Item",
                column: "present_card_id",
                principalTable: "Present_Card",
                principalColumn: "present_card_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Employee___role___6C190EBB",
                table: "Employee_Marketplace",
                column: "role_id",
                principalTable: "Role_Employee",
                principalColumn: "role_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Employee___wareh__6D0D32F4",
                table: "Employee_Marketplace",
                column: "warehouse_id",
                principalTable: "Warehouse",
                principalColumn: "warehouse_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Order_Ite__cart___3E52440B",
                table: "Order_Items",
                column: "cart_item_id",
                principalTable: "Cart_Item",
                principalColumn: "cart_item_id");

            migrationBuilder.AddForeignKey(
                name: "FK__Order_Ite__order__3D5E1FD2",
                table: "Order_Items",
                column: "order_id",
                principalTable: "Orders",
                principalColumn: "order_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Orders__byer_id__398D8EEE",
                table: "Orders",
                column: "byer_id",
                principalTable: "Byer",
                principalColumn: "email",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Present_C__selle__30F848ED",
                table: "Present_Card",
                column: "seller_id",
                principalTable: "Seller",
                principalColumn: "seller_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Present_C__disco__5EBF139D",
                table: "Present_Card_Discount",
                column: "discount_id",
                principalTable: "Discount",
                principalColumn: "discount_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Present_C__prese__5DCAEF64",
                table: "Present_Card_Discount",
                column: "present_card_id",
                principalTable: "Present_Card",
                principalColumn: "present_card_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Product_A__attri__5629CD9C",
                table: "Product_Attribute_Category",
                column: "attribute_id",
                principalTable: "Category_Attribute",
                principalColumn: "attribute_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Product_A__categ__571DF1D5",
                table: "Product_Attribute_Category",
                column: "category_id",
                principalTable: "Category",
                principalColumn: "category_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Product_A__attri__5AEE82B9",
                table: "Product_Attribute_Value",
                column: "attribute_category_id",
                principalTable: "Product_Attribute_Category",
                principalColumn: "attribute_category_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Product_A__prese__59FA5E80",
                table: "Product_Attribute_Value",
                column: "present_card_id",
                principalTable: "Present_Card",
                principalColumn: "present_card_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Product_P__id_wa__4E88ABD4",
                table: "Product_Place",
                column: "id_warehouse",
                principalTable: "Warehouse",
                principalColumn: "warehouse_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Product_P__prese__4D94879B",
                table: "Product_Place",
                column: "present_card_id",
                principalTable: "Present_Card",
                principalColumn: "present_card_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Product_P__prese__5165187F",
                table: "Product_Price",
                column: "present_card_id",
                principalTable: "Present_Card",
                principalColumn: "present_card_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Questions__byer___4222D4EF",
                table: "Questions",
                column: "byer_id",
                principalTable: "Byer",
                principalColumn: "email",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Questions__prese__4316F928",
                table: "Questions",
                column: "present_card_id",
                principalTable: "Present_Card",
                principalColumn: "present_card_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Reviews__order_i__47DBAE45",
                table: "Reviews",
                column: "order_items_id",
                principalTable: "Order_Items",
                principalColumn: "count",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Status_Hi__dicti__6477ECF3",
                table: "Status_History_Order",
                column: "dictionary_status_history_id",
                principalTable: "Dictionary_Status_History",
                principalColumn: "dictionary_status_history_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Status_Hi__order__656C112C",
                table: "Status_History_Order",
                column: "order_id",
                principalTable: "Orders",
                principalColumn: "order_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Task__order_id__72C60C4A",
                table: "Task",
                column: "order_id",
                principalTable: "Orders",
                principalColumn: "order_id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK__Task__warehouse___71D1E811",
                table: "Task",
                column: "warehouse_id",
                principalTable: "Warehouse",
                principalColumn: "warehouse_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Task_Comp__descr__778AC167",
                table: "Task_Completion_Status",
                column: "description_id",
                principalTable: "Title_Description",
                principalColumn: "description_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Task_Hist__emplo__7D439ABD",
                table: "Task_History",
                column: "employee_marketplace_id",
                principalTable: "Employee_Marketplace",
                principalColumn: "employee_marketplace_id");

            migrationBuilder.AddForeignKey(
                name: "FK__Task_Hist__selle__7E37BEF6",
                table: "Task_History",
                column: "seller_id",
                principalTable: "Seller",
                principalColumn: "seller_id");

            migrationBuilder.AddForeignKey(
                name: "FK__Task_Hist__statu__7C4F7684",
                table: "Task_History",
                column: "status_task_id",
                principalTable: "Task_Completion_Status",
                principalColumn: "status_task_id");

            migrationBuilder.AddForeignKey(
                name: "FK__Task_Hist__task___7B5B524B",
                table: "Task_History",
                column: "task_id",
                principalTable: "Task",
                principalColumn: "task_id");

            migrationBuilder.AddForeignKey(
                name: "FK__Work_Log__user_i__01142BA1",
                table: "Work_Log",
                column: "user_id",
                principalTable: "Employee_Marketplace",
                principalColumn: "employee_marketplace_id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
