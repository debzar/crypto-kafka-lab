namespace AlertConsumer.Abstractions;

public interface IDeserializer<T>
{
    T Deserialize(string json);
}
