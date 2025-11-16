using System;
using System.Collections.Generic;
using System.Linq;

namespace nhan
{
    public class QuanLyCongViec
    {
        public List<CongViec> DanhSach { get; private set; }

        public QuanLyCongViec()
        {
            DanhSach = new List<CongViec>();
        }
        public void Them(CongViec cv)
        {
            cv.Ma = DanhSach.Count + 1;
            DanhSach.Add(cv);
        }
        public void Sua(int ma, string ten, string trangThai, DateTime han)
        {
            var cv = DanhSach.FirstOrDefault(x => x.Ma == ma);
            if (cv != null)
            {
                cv.Ten = ten;
                cv.TrangThai = trangThai;
                cv.HanHoanThanh = han;
            }
        }
        public void Xoa(int ma)
        {
            var cv = DanhSach.FirstOrDefault(x => x.Ma == ma);
            if (cv != null)
            {
                DanhSach.Remove(cv);
            }
        }
    }
}
