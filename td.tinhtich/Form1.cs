using System;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;

namespace td.tinhtich
{
    public partial class Form1 : Form
    {
        // ==== Định nghĩa class Params ở ngoài hàm Form1() ====
        public class Params
        {
            public Thread t;   // Đối tượng quản lý thread tương ứng
            public int sr;     // Hàng bắt đầu tính
            public int er;     // Hàng kết thúc tính +1
            public int id;     // Chỉ số thread trong danh sách quản lý

            public Params(Thread t, int s, int e, int i)
            {
                this.t = t;
                sr = s;
                er = e;
                id = i;
            }
        }

        // ==== Khai báo biến cấp lớp ====
        double[,] A;
        double[,] B;
        double[,] C;
        int N;

        int[] stateLst = new int[20];                // Trạng thái thread
        TimeSpan[] dateLst = new TimeSpan[20];       // Thời gian tính thread
        ProcessPriorityClass myPrio = ProcessPriorityClass.Normal;
        Process MyProc;

        ThreadPriority[] tPrio =
        {
            ThreadPriority.Lowest,
            ThreadPriority.BelowNormal,
            ThreadPriority.Normal,
            ThreadPriority.AboveNormal,
            ThreadPriority.Highest
        };

        public Form1()
        {
            InitializeComponent();
            //thêm vào các lệnh khởi tạo sau đây
            lbKetqua.Items.Clear();
            //khởi tạo các ma trận A, B, C
            N = 1000;
            A = new double[N, N];
            B = new double[N, N];
            C = new double[N, N];
            int h, c;
            for (h = 0; h < N; h++)
                for (c = 0; c < N; c++)
                    A[h, c] = B[h, c] = c;
        }

        // ==== Hàm tính tích ====
        void TinhTich(object obj)
        {
            DateTime t1 = DateTime.Now;
            Params p = (Params)obj;

            for (int h = p.sr; h < p.er; h++)
            {
                for (int c = 0; c < N; c++)
                {
                    double s = 0;
                    for (int k = 0; k < N; k++)
                        s += A[h, k] * B[k, c];

                    C[h, c] = s;
                }
            }

            stateLst[p.id] = 1;                               // Đánh dấu xong
            dateLst[p.id] = DateTime.Now.Subtract(t1);        // Ghi thời gian
        }

        private void btncham_Click(object sender, EventArgs e)
        {
            myPrio = ProcessPriorityClass.BelowNormal; // Chế độ chậm
        }

        private void btnNhanh_Click(object sender, EventArgs e)
        {
            myPrio = ProcessPriorityClass.RealTime; // Chế độ nhanh
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            MyProc = Process.GetCurrentProcess();
            MyProc.PriorityClass = myPrio;

            int cnt = Int32.Parse(txtThreads.Text);
            DateTime t1 = DateTime.Now;

            if (cnt == 1)
            {
                // Thuật giải tuần tự
                TinhTich(new Params(null, 0, N, 0));
            }
            else
            {
                // Thuật giải song song
                Thread t;
                for (int i = 0; i < cnt - 1; i++)
                {
                    stateLst[i] = 0;
                    t = new Thread(new ParameterizedThreadStart(TinhTich));
                    t.Priority = tPrio[i % 5];

                    lbKetqua.Items.Add($"Thread {i} có độ ưu tiên = {t.Priority}");
                    t.Start(new Params(t, i * N / cnt, (i + 1) * N / cnt, i));
                }

                // Thread chính tính phần còn lại
                TinhTich(new Params(null, (cnt - 1) * N / cnt, N, cnt - 1));

                // Chờ thread con kết thúc
                for (int i = 0; i < cnt - 1; i++)
                    while (stateLst[i] == 0) ;
            }

            DateTime t2 = DateTime.Now;
            TimeSpan diff = t2.Subtract(t1);

            lbKetqua.Items.Add($"Ứng dụng đã chạy với quyền {myPrio}");

            for (int i = 0; i < cnt - 1; i++)
            {
                diff = dateLst[i];
                lbKetqua.Items.Add($"Thread {i} chạy tốn {diff.Minutes:D2} phút {diff.Seconds:D2} giây {diff.Milliseconds:D3} ms");
            }

            lbKetqua.Items.Add($"{cnt} threads ==> Thời gian chạy là {diff.Minutes:D2} phút {diff.Seconds:D2} giây {diff.Milliseconds:D3} ms");
        }
    }
}
