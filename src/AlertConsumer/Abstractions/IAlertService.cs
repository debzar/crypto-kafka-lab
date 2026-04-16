using AlertConsumer.Models;

namespace AlertConsumer.Abstractions;

public interface IAlertService
{
    void EvaluateAndAlert(CryptoPrice price);
}
