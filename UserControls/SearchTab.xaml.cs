using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using XNKApp.Models;

namespace XNKApp.UserControls
{
    /// <summary>
    /// Interaction logic for SearchTab.xaml
    /// </summary>
    public partial class SearchTab : UserControl
    {
        public SearchTab()
        {
            InitializeComponent();
            List<ItemInfoModel> items = new List<ItemInfoModel>();
            items.Add(new ItemInfoModel()
            {
                Id = 31717379,
                So_TK_VNACCS = "304446761860",
                Ma_PLTT_SC = "",
                Ma_LH = "E42",
                Ma_HQ = "03PA",
                Ten_HQ = "CC HQ QL hàng ĐT-GC Hải Phòng",
                Ngay_DK = "31/12/2021 08:12:28 SA",
                Ma_DN = "0201988460",
                Ten_DN = "CôNG TY TNHH CôNG NGHỆ VẬT LIỆU XâY DỰNG JINKA",
                Don_vi_Doi_Tac = "ALWAYS RICH INDUSTRIAL LTD.",
                N502A_YUSYA1 = "29F-1, NO, 213, CHAOFU ROAD",
                N502A_YUSYA2 = "XITUN DISTRICT, TAICHUNG, 40757,",
                N502A_YUSYA3 = "TAICHUNG,",
                N502A_YUSYA4 = "TAIWAN",
                Nuoc_NK = "TW ",
                Ma_Cang_Dich_CC = "USSAV",
                Ten_Cang_Dich_CC = "SAVANNAH - GA",
                So_GP_1 = "",
                Ghi_Chu = "PTTT:KC=TT. HANG DONG 55 PP = 2868 CARTONS.",
                Ma_Hang_KB = "39181011",
                Ten_Hang = "Tấm nhựa trải sàn dạng tấm, chất liệu nhựa PVC, MOHAWK, vinyl floor tiles, (6''*48''*2.0mm) , hàng mới 100%",
                Luong = "5244,62",
                Ma_DVT_1 = "MTK ",
                Ten_DVT_1 = "Mét vuông",
                Tri_Gia_KB = "17307,35",
                DGia_KB = "3,3",
                TS_XNK = "0",
                Thue_XNK = "0",
                Ma_Don_Vi_Uy_Thac = "",
                Ten_DV_Uy_Thac = "",
                Tri_Gia_TT_S = "394867190,3"
            });
            items.Add(new ItemInfoModel()
            {
                Id = 31951045,
                So_TK_VNACCS = "304447651710",
                Ma_PLTT_SC = "",
                Ma_LH = "B11",
                Ma_HQ = "03PJ",
                Ten_HQ = "CC HQ Hải Dương",
                Ngay_DK = "31/12/2021 08:12:28 SA",
                Ma_DN = "0201988460",
                Ten_DN = "CôNG TY CỔ PHẦN VẬT LIỆU XâY DỰNG CôNG NGHỆ CAO AN CƯờNG",
                Don_vi_Doi_Tac = "ALWAYS RICH INDUSTRIAL LTD.",
                N502A_YUSYA1 = "29F-1, NO, 213, CHAOFU ROAD",
                N502A_YUSYA2 = "XITUN DISTRICT, TAICHUNG, 40757,",
                N502A_YUSYA3 = "TAICHUNG,",
                N502A_YUSYA4 = "TAIWAN",
                Nuoc_NK = "TW ",
                Ma_Cang_Dich_CC = "USSAV",
                Ten_Cang_Dich_CC = "SAVANNAH - GA",
                So_GP_1 = "",
                Ghi_Chu = "PAYMENT TERM TT, KTTT: 03CEC04 - TIEP VAN NAM PHAT",
                Ma_Hang_KB = "39181011",
                Ten_Hang = "Tấm sàn SPC  SA343  được sản xuất từ  nhựa PVC, kích thước 1220 x183mm. Hàng mới 100%#&VN",
                Luong = "5244,62",
                Ma_DVT_1 = "MTK ",
                Ten_DVT_1 = "Mét vuông",
                Tri_Gia_KB = "17307,35",
                DGia_KB = "3,3",
                TS_XNK = "0",
                Thue_XNK = "0",
                Ma_Don_Vi_Uy_Thac = "",
                Ten_DV_Uy_Thac = "",
                Tri_Gia_TT_S = "394867190,3"
            });
            items.Add(new ItemInfoModel()
            {
                Id = 31987507,
                So_TK_VNACCS = "304447651710",
                Ma_PLTT_SC = "",
                Ma_LH = "B11",
                Ma_HQ = "03PJ",
                Ten_HQ = "CC HQ Hải Dương",
                Ngay_DK = "31/12/2021 08:12:28 SA",
                Ma_DN = "0201988460",
                Ten_DN = "CôNG TY Cổ PHầN VậT LIệU XâY DựNG CôNG NGHệ CAO AN CườNG",
                Don_vi_Doi_Tac = "ALWAYS RICH INDUSTRIAL LTD.",
                N502A_YUSYA1 = "29F-1, NO, 213, CHAOFU ROAD",
                N502A_YUSYA2 = "XITUN DISTRICT, TAICHUNG, 40757,",
                N502A_YUSYA3 = "TAICHUNG,",
                N502A_YUSYA4 = "TAIWAN",
                Nuoc_NK = "TW ",
                Ma_Cang_Dich_CC = "USSAV",
                Ten_Cang_Dich_CC = "SAVANNAH - GA",
                So_GP_1 = "",
                Ghi_Chu = "PAYMENT TERM TT, KTTT: 03CEC04 - TIEP VAN NAM PHAT",
                Ma_Hang_KB = "39181011",
                Ten_Hang = "Tấm trải sàn bằng nhựa Vinyl, kích thước 181x1220 mm, độ dày cả đế 5.0 mm. Nhà sản xuất: Công ty cổ phần công nghiệp Á Mỹ, mới 100%",
                Luong = "5244,62",
                Ma_DVT_1 = "MTK ",
                Ten_DVT_1 = "Mét vuông",
                Tri_Gia_KB = "17307,35",
                DGia_KB = "3,3",
                TS_XNK = "0",
                Thue_XNK = "0",
                Ma_Don_Vi_Uy_Thac = "",
                Ten_DV_Uy_Thac = "",
                Tri_Gia_TT_S = "394867190,3"
            });
            items.Add(new ItemInfoModel()
            {
                Id = 41785153,
                So_TK_VNACCS = "304447651710",
                Ma_PLTT_SC = "",
                Ma_LH = "B11",
                Ma_HQ = "03PJ",
                Ten_HQ = "CC HQ Quản lý các KCN Bắc Giang",
                Ngay_DK = "31/12/2021 08:12:28 SA",
                Ma_DN = "0201988460",
                Ten_DN = "CôNG TY TNHH JUFENG NEW MATERIALS VIệT NAM",
                Don_vi_Doi_Tac = "ALWAYS RICH INDUSTRIAL LTD.",
                N502A_YUSYA1 = "29F-1, NO, 213, CHAOFU ROAD",
                N502A_YUSYA2 = "XITUN DISTRICT, TAICHUNG, 40757,",
                N502A_YUSYA3 = "TAICHUNG,",
                N502A_YUSYA4 = "TAIWAN",
                Nuoc_NK = "TW ",
                Ma_Cang_Dich_CC = "USSAV",
                Ten_Cang_Dich_CC = "SAVANNAH - GA",
                So_GP_1 = "",
                Ghi_Chu = "PAYMENT TERM TT, KTTT: 03CEC04 - TIEP VAN NAM PHAT",
                Ma_Hang_KB = "39181011",
                Ten_Hang = "Sàn nhựa LVT, 67824.167.0648V.VT, LVT  flooring 1219.2*152.4*2/0.15mm, 101116038. Hàng mới 100%",
                Luong = "5244,62",
                Ma_DVT_1 = "MTK ",
                Ten_DVT_1 = "Mét vuông",
                Tri_Gia_KB = "17307,35",
                DGia_KB = "3,3",
                TS_XNK = "0",
                Thue_XNK = "0",
                Ma_Don_Vi_Uy_Thac = "",
                Ten_DV_Uy_Thac = "",
                Tri_Gia_TT_S = "394867190,3"
            });
            items.Add(new ItemInfoModel()
            {
                Id = 41841338,
                So_TK_VNACCS = "304447651710",
                Ma_PLTT_SC = "",
                Ma_LH = "B11",
                Ma_HQ = "03PJ",
                Ten_HQ = "CC HQ Vĩnh Phúc (HQ Hà Nội)",
                Ngay_DK = "31/12/2021 08:12:28 SA",
                Ma_DN = "0201988460",
                Ten_DN = "CôNG TY Cổ PHầN CôNG NGHIệP HERA",
                Don_vi_Doi_Tac = "ALWAYS RICH INDUSTRIAL LTD.",
                N502A_YUSYA1 = "29F-1, NO, 213, CHAOFU ROAD",
                N502A_YUSYA2 = "XITUN DISTRICT, TAICHUNG, 40757,",
                N502A_YUSYA3 = "TAICHUNG,",
                N502A_YUSYA4 = "TAIWAN",
                Nuoc_NK = "TW ",
                Ma_Cang_Dich_CC = "USSAV",
                Ten_Cang_Dich_CC = "SAVANNAH - GA",
                So_GP_1 = "",
                Ghi_Chu = "PAYMENT TERM TT, KTTT: 03CEC04 - TIEP VAN NAM PHAT",
                Ma_Hang_KB = "39181011",
                Ten_Hang = "Tấm trải sàn bằng nhựa Vinyl, kích thước 181x300 mm, độ dày cả đế 5.0 mm. Nhà sản xuất: Công ty cổ phần công nghiệp Á Mỹ, mới 100%",
                Luong = "5244,62",
                Ma_DVT_1 = "MTK ",
                Ten_DVT_1 = "Mét vuông",
                Tri_Gia_KB = "17307,35",
                DGia_KB = "3,3",
                TS_XNK = "0",
                Thue_XNK = "0",
                Ma_Don_Vi_Uy_Thac = "",
                Ten_DV_Uy_Thac = "",
                Tri_Gia_TT_S = "394867190,3"
            });
            items.Add(new ItemInfoModel()
            {
                Id = 31717379,
                So_TK_VNACCS = "304446761860",
                Ma_PLTT_SC = "",
                Ma_LH = "E42",
                Ma_HQ = "03PA",
                Ten_HQ = "CC HQ QL hàng ĐT-GC Hải Phòng",
                Ngay_DK = "31/12/2021 08:12:28 SA",
                Ma_DN = "0201988460",
                Ten_DN = "CôNG TY TNHH CôNG NGHỆ VẬT LIỆU XâY DỰNG JINKA",
                Don_vi_Doi_Tac = "ALWAYS RICH INDUSTRIAL LTD.",
                N502A_YUSYA1 = "29F-1, NO, 213, CHAOFU ROAD",
                N502A_YUSYA2 = "XITUN DISTRICT, TAICHUNG, 40757,",
                N502A_YUSYA3 = "TAICHUNG,",
                N502A_YUSYA4 = "TAIWAN",
                Nuoc_NK = "TW ",
                Ma_Cang_Dich_CC = "USSAV",
                Ten_Cang_Dich_CC = "SAVANNAH - GA",
                So_GP_1 = "",
                Ghi_Chu = "PTTT:KC=TT. HANG DONG 55 PP = 2868 CARTONS.",
                Ma_Hang_KB = "39181011",
                Ten_Hang = "Tấm nhựa trải sàn dạng tấm, chất liệu nhựa PVC, MOHAWK, vinyl floor tiles, (6''*48''*2.0mm) , hàng mới 100%",
                Luong = "5244,62",
                Ma_DVT_1 = "MTK ",
                Ten_DVT_1 = "Mét vuông",
                Tri_Gia_KB = "17307,35",
                DGia_KB = "3,3",
                TS_XNK = "0",
                Thue_XNK = "0",
                Ma_Don_Vi_Uy_Thac = "",
                Ten_DV_Uy_Thac = "",
                Tri_Gia_TT_S = "394867190,3"
            });
            items.Add(new ItemInfoModel()
            {
                Id = 31987507,
                So_TK_VNACCS = "304447651710",
                Ma_PLTT_SC = "",
                Ma_LH = "B11",
                Ma_HQ = "03PJ",
                Ten_HQ = "CC HQ Hải Dương",
                Ngay_DK = "31/12/2021 08:12:28 SA",
                Ma_DN = "0201988460",
                Ten_DN = "CôNG TY Cổ PHầN VậT LIệU XâY DựNG CôNG NGHệ CAO AN CườNG",
                Don_vi_Doi_Tac = "ALWAYS RICH INDUSTRIAL LTD.",
                N502A_YUSYA1 = "29F-1, NO, 213, CHAOFU ROAD",
                N502A_YUSYA2 = "XITUN DISTRICT, TAICHUNG, 40757,",
                N502A_YUSYA3 = "TAICHUNG,",
                N502A_YUSYA4 = "TAIWAN",
                Nuoc_NK = "TW ",
                Ma_Cang_Dich_CC = "USSAV",
                Ten_Cang_Dich_CC = "SAVANNAH - GA",
                So_GP_1 = "",
                Ghi_Chu = "PAYMENT TERM TT, KTTT: 03CEC04 - TIEP VAN NAM PHAT",
                Ma_Hang_KB = "39181011",
                Ten_Hang = "Tấm trải sàn bằng nhựa Vinyl, kích thước 181x1220 mm, độ dày cả đế 5.0 mm. Nhà sản xuất: Công ty cổ phần công nghiệp Á Mỹ, mới 100%",
                Luong = "5244,62",
                Ma_DVT_1 = "MTK ",
                Ten_DVT_1 = "Mét vuông",
                Tri_Gia_KB = "17307,35",
                DGia_KB = "3,3",
                TS_XNK = "0",
                Thue_XNK = "0",
                Ma_Don_Vi_Uy_Thac = "",
                Ten_DV_Uy_Thac = "",
                Tri_Gia_TT_S = "394867190,3"
            });

            lv_item_card.ItemsSource = items;
        }
        private void listViewItem_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
