using System;

namespace nhan
{
    public class HoanThanhCV
    {
        public int Ma { get; set; }
        public string Ten { get; set; }
        public DateTime NgayHoanThanh { get; set; }
        public string GhiChu { get; set; }
        public HoanThanhCV() { }
        public HoanThanhCV(int ma, string ten, DateTime ngayHoanThanh, string ghiChu = "")
        {
            Ma = ma;
            Ten = ten;
            NgayHoanThanh = ngayHoanThanh;
            GhiChu = ghiChu;
        }
    }
}
