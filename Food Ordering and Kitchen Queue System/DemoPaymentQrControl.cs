using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    /// <summary>Scannable sample QR. Its payload is demo text, not a live payment request.</summary>
    public sealed class DemoPaymentQrControl : Control
    {
        private bool[,] modules;
        private string payload;

        public DemoPaymentQrControl()
            : this("PAY-DEMO-1053-635.04")
        {
        }

        public DemoPaymentQrControl(string payload)
        {
            Size = new Size(190, 190);
            BackColor = Color.White;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            SetPayload(payload);
        }

        public string Payload { get { return payload; } }

        public void SetPayload(string value)
        {
            if (String.IsNullOrWhiteSpace(value)) throw new ArgumentException("A QR payment payload is required.", "value");
            string normalized = value.ToUpperInvariant();
            const string alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ $%*+-./:";
            if (normalized.Length > 25 || normalized.Any(character => alphabet.IndexOf(character) < 0))
                throw new ArgumentException("The demo QR payload must use QR alphanumeric characters and fit a version 1 code.", "value");
            payload = normalized;
            modules = BuildQr(payload);
            AccessibleName = "Demo payment QR containing " + payload;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.None;
            e.Graphics.Clear(Color.White);
            const int quiet = 4;
            int count = modules.GetLength(0);
            float cell = Math.Min((Width - 16f) / (count + quiet * 2), (Height - 16f) / (count + quiet * 2));
            float side = cell * count;
            float left = (Width - side) / 2f;
            float top = (Height - side) / 2f;
            using (var brush = new SolidBrush(Color.FromArgb(14, 48, 39)))
                for (int y = 0; y < count; y++)
                    for (int x = 0; x < count; x++)
                        if (modules[y, x]) e.Graphics.FillRectangle(brush, left + x * cell, top + y * cell, (float)Math.Ceiling(cell), (float)Math.Ceiling(cell));
        }

        private static bool[,] BuildQr(string text)
        {
            const int size = 21;
            bool[,] matrix = new bool[size, size];
            bool[,] reserved = new bool[size, size];
            DrawFinder(matrix, reserved, 0, 0);
            DrawFinder(matrix, reserved, size - 7, 0);
            DrawFinder(matrix, reserved, 0, size - 7);
            for (int i = 8; i < size - 8; i++)
            {
                SetReserved(matrix, reserved, 6, i, i % 2 == 0);
                SetReserved(matrix, reserved, i, 6, i % 2 == 0);
            }
            DrawFormat(matrix, reserved, 0);

            List<bool> bits = EncodeAlphanumeric(text);
            List<byte> data = BitsToBytes(bits, 19);
            List<byte> ecc = ReedSolomon(data, 7);
            data.AddRange(ecc);
            bits.Clear();
            foreach (byte value in data) AppendBits(bits, value, 8);

            int bitIndex = 0;
            bool upward = true;
            for (int right = size - 1; right >= 1; right -= 2)
            {
                if (right == 6) right--;
                for (int offset = 0; offset < size; offset++)
                {
                    int y = upward ? size - 1 - offset : offset;
                    for (int side = 0; side < 2; side++)
                    {
                        int x = right - side;
                        if (reserved[y, x]) continue;
                        bool bit = bitIndex < bits.Count && bits[bitIndex++];
                        matrix[y, x] = bit ^ ((x + y) % 2 == 0); // mask 0
                    }
                }
                upward = !upward;
            }

            return matrix;
        }

        private static void DrawFinder(bool[,] matrix, bool[,] reserved, int left, int top)
        {
            int size = matrix.GetLength(0);
            for (int dy = -1; dy <= 7; dy++)
                for (int dx = -1; dx <= 7; dx++)
                {
                    int x = left + dx, y = top + dy;
                    if (x < 0 || y < 0 || x >= size || y >= size) continue;
                    bool finder = dx >= 0 && dx <= 6 && dy >= 0 && dy <= 6 &&
                        (dx == 0 || dx == 6 || dy == 0 || dy == 6 || (dx >= 2 && dx <= 4 && dy >= 2 && dy <= 4));
                    SetReserved(matrix, reserved, x, y, finder);
                }
        }

        private static void DrawFormat(bool[,] matrix, bool[,] reserved, int mask)
        {
            int size = matrix.GetLength(0);
            int value = (1 << 3) | mask; // error correction L
            int remainder = value;
            for (int i = 0; i < 10; i++) remainder = (remainder << 1) ^ (((remainder >> 9) & 1) * 0x537);
            int format = ((value << 10) | remainder) ^ 0x5412;
            for (int i = 0; i <= 5; i++) SetReserved(matrix, reserved, 8, i, ((format >> i) & 1) != 0);
            SetReserved(matrix, reserved, 8, 7, ((format >> 6) & 1) != 0);
            SetReserved(matrix, reserved, 8, 8, ((format >> 7) & 1) != 0);
            SetReserved(matrix, reserved, 7, 8, ((format >> 8) & 1) != 0);
            for (int i = 9; i < 15; i++) SetReserved(matrix, reserved, 14 - i, 8, ((format >> i) & 1) != 0);
            for (int i = 0; i < 8; i++) SetReserved(matrix, reserved, size - 1 - i, 8, ((format >> i) & 1) != 0);
            for (int i = 8; i < 15; i++) SetReserved(matrix, reserved, 8, size - 15 + i, ((format >> i) & 1) != 0);
            matrix[size - 8, 8] = true;
        }

        private static void SetReserved(bool[,] matrix, bool[,] reserved, int x, int y, bool dark)
        {
            matrix[y, x] = dark;
            reserved[y, x] = true;
        }

        private static List<bool> EncodeAlphanumeric(string text)
        {
            const string alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ $%*+-./:";
            text = text.ToUpperInvariant();
            List<bool> bits = new List<bool>();
            AppendBits(bits, 2, 4); // alphanumeric mode
            AppendBits(bits, text.Length, 9);
            int index = 0;
            while (index + 1 < text.Length)
            {
                int pair = alphabet.IndexOf(text[index]) * 45 + alphabet.IndexOf(text[index + 1]);
                AppendBits(bits, pair, 11);
                index += 2;
            }
            if (index < text.Length) AppendBits(bits, alphabet.IndexOf(text[index]), 6);
            int capacity = 19 * 8;
            for (int i = 0; i < 4 && bits.Count < capacity; i++) bits.Add(false);
            while (bits.Count % 8 != 0) bits.Add(false);
            return bits;
        }

        private static void AppendBits(List<bool> bits, int value, int count)
        {
            for (int i = count - 1; i >= 0; i--) bits.Add(((value >> i) & 1) != 0);
        }

        private static List<byte> BitsToBytes(List<bool> bits, int count)
        {
            List<byte> result = new List<byte>();
            for (int i = 0; i < bits.Count; i += 8)
            {
                int value = 0;
                for (int b = 0; b < 8; b++) value = (value << 1) | (i + b < bits.Count && bits[i + b] ? 1 : 0);
                result.Add((byte)value);
            }
            byte[] pad = { 0xEC, 0x11 };
            while (result.Count < count) result.Add(pad[(result.Count - bits.Count / 8) % 2]);
            return result;
        }

        private static List<byte> ReedSolomon(List<byte> data, int degree)
        {
            List<byte> generator = new List<byte> { 1 };
            byte root = 1;
            for (int i = 0; i < degree; i++)
            {
                List<byte> next = new List<byte>(new byte[generator.Count + 1]);
                for (int j = 0; j < generator.Count; j++)
                {
                    next[j] ^= generator[j];
                    next[j + 1] ^= Multiply(generator[j], root);
                }
                generator = next;
                root = Multiply(root, 2);
            }
            List<byte> work = new List<byte>(data);
            for (int i = 0; i < degree; i++) work.Add(0);
            for (int i = 0; i < data.Count; i++)
            {
                byte factor = work[i];
                if (factor == 0) continue;
                for (int j = 0; j < generator.Count; j++) work[i + j] ^= Multiply(generator[j], factor);
            }
            return work.GetRange(data.Count, degree);
        }

        private static byte Multiply(byte x, byte y)
        {
            int z = 0;
            for (int i = 7; i >= 0; i--)
            {
                z = (z << 1) ^ (((z >> 7) & 1) * 0x11D);
                z ^= ((y >> i) & 1) * x;
            }
            return (byte)z;
        }
    }
}
