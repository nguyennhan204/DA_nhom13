using System;

namespace nhan
{
    public class CongViec
    {
        public int Ma { get; set; }
        public string Ten { get; set; }
        public string TrangThai { get; set; }
        public DateTime HanHoanThanh { get; set; }
        public CongViec() { }
        public CongViec(int ma, string ten, string trangThai, DateTime han)
        {
            Ma = ma;
            Ten = ten;
            TrangThai = trangThai;
            HanHoanThanh = han;
        }
    }
}
