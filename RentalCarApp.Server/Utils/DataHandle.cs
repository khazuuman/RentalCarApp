namespace RentalCarApp.Server.Utils
{
    public class DataHandle
    {
        public void MapProperties(object source, object destination)
        {
            if (source == null || destination == null) return;

            var srcProps = source.GetType().GetProperties();
            var destProps = destination.GetType().GetProperties();

            foreach (var destProp in destProps)
            {
                var srcProp = srcProps.FirstOrDefault(p => p.Name == destProp.Name);

                if (srcProp != null && srcProp.CanRead && destProp.CanWrite)
                {
                    var value = srcProp.GetValue(source);

                    if (value != null)
                    {
                        destProp.SetValue(destination, value);
                    }
                }
            }
        }
    }
}
