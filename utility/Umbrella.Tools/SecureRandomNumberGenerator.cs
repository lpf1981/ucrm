/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：安全随机数发生器 
* │　作    者：David.Liu
* │  
* │　版    本：1.0
* │　创建时间：chingcy - 20200721     
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Tools
* │　类    名：SecureRandomNumberGenerator
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Security.Cryptography;

namespace Umbrella.Tools
{
    public class SecureRandomNumberGenerator : RandomNumberGenerator
    {
        #region Field

        private bool _disposed = false;
        private readonly RandomNumberGenerator _rng;

        #endregion

        #region Constructor

        public SecureRandomNumberGenerator()
        {
            _rng = Create();
        }

        #endregion

        #region Methods

        public int Next()
        {
            var data = new byte[sizeof(int)];
            _rng.GetBytes(data);
            return BitConverter.ToInt32(data, 0) & (int.MaxValue - 1);
        }

        public int Next(int maxValue)
        {
            return Next(0, maxValue);
        }

        public int Next(int minValue, int maxValue)
        {
            if (minValue > maxValue)
            {
                throw new ArgumentOutOfRangeException();
            }
            return (int)Math.Floor(minValue + ((double)maxValue - minValue) * NextDouble());
        }

        public double NextDouble()
        {
            var data = new byte[sizeof(uint)];
            _rng.GetBytes(data);
            var randUint = BitConverter.ToUInt32(data, 0);
            return randUint / (uint.MaxValue + 1.0);
        }

        public async Task<string> GenerateAsync(string prefix)
        {
            var date = DateTime.Now.ToString("yyyyMMdd");
            var noPrefix = prefix + date;
            var no = Next(86400);

            return noPrefix + no.ToString("D6"); // D6 = 补足 6 位，不足补 0
        }


        public override void GetBytes(byte[] data)
        {
            _rng.GetBytes(data);
        }

        public override void GetNonZeroBytes(byte[] data)
        {
            _rng.GetNonZeroBytes(data);
        }

        /// <summary>
        /// Dispose secure random
        /// </summary>
        public new void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        // Protected implementation of Dispose pattern.
        protected override void Dispose(bool disposing)
        {
            if (_disposed)
                return;

            if (disposing)
            {
                _rng?.Dispose();
            }

            _disposed = true;
        }

        #endregion
    }
}
