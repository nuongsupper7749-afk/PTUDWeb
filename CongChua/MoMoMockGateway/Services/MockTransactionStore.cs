using System.Collections.Concurrent;
using MoMoMockGateway.Models;

namespace MoMoMockGateway.Services
{
    public class MockTransactionStore
    {
        private readonly ConcurrentDictionary<string, MockWalletTransaction> _byOrderId = new(StringComparer.OrdinalIgnoreCase);
        private readonly ConcurrentDictionary<long, MockWalletTransaction> _byTransId = new();
        private long _transSequence = 4026120000L;

        public long NextTransId() => Interlocked.Increment(ref _transSequence);

        public bool TryAdd(MockWalletTransaction tx)
        {
            if (!_byOrderId.TryAdd(tx.OrderId, tx))
                return false;
            return true;
        }

        public MockWalletTransaction? GetByOrderId(string orderId)
        {
            if (!_byOrderId.TryGetValue(orderId, out var tx)) return null;
            CheckExpiration(tx);
            return tx;
        }

        public MockWalletTransaction? GetByTransId(long transId)
        {
            if (!_byTransId.TryGetValue(transId, out var tx)) return null;
            CheckExpiration(tx);
            return tx;
        }

        public void RegisterTransId(MockWalletTransaction tx)
        {
            if (tx.TransId > 0)
            {
                _byTransId[tx.TransId] = tx;
            }
        }

        public IReadOnlyList<MockWalletTransaction> GetAll()
        {
            var list = _byOrderId.Values.OrderByDescending(x => x.CreatedAt).ToList();
            foreach (var tx in list) CheckExpiration(tx);
            return list;
        }

        private static void CheckExpiration(MockWalletTransaction tx)
        {
            lock (tx)
            {
                if (tx.Status == "Pending" && DateTime.Now > tx.ExpiresAt)
                {
                    tx.Status = "Expired";
                    tx.ResultCode = 1005;
                    tx.Message = "Giao dịch đã hết hạn (URL hoặc mã QR thanh toán đã quá thời gian hiệu lực).";
                    tx.UpdatedAt = DateTime.Now;
                }
            }
        }
    }
}
