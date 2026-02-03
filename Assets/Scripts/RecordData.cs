using System.IO;
using System.Runtime.Serialization;

[DataContract]
public class RecordData
{
    [DataMember]
    public string name;
    [DataMember]
    public int duration;

    public RecordData(string name, int duration)
    {
        this.name = name;
        this.duration = duration;
    }
}   // End of class
