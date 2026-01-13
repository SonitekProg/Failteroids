using UnityEngine;

public class Television
{
    enum Source { Channel, Device1, Device2, Device3 }
    private int channel, volume;
    private bool isMuted, isOn;
    private string device1, device2, device3;
    private Source currentSource;

    public Television()
    {

    }

    public string currentChannel { get; private set; }

    public void channelUp()
    {
        channel++;
        if (channel > 100)
            channel = 2;
        currentChannel = channel.ToString();
        currentSource = Source.Channel;
    }
    public void channelDown()
    {
        channel--;
        if (channel < 2)
            channel = 100;
        currentChannel = channel.ToString();
        currentSource = Source.Channel;
    }
    public void setChannel(int newChannel)
    {
        newChannel = Mathf.Clamp(channel, 2, 99);
        currentChannel = channel.ToString();
        currentSource = Source.Channel;
    }

    public void volumeUp()
    {
        volume++;
        volume = Mathf.Clamp(volume, 0, 100);
        isMuted = false;
    }
    public void volumeDown()
    {
        volume--;
        volume = Mathf.Clamp(volume, 0, 100);
        isMuted = volume == 0;
    }
    public void mute()
    {
        isMuted = !isMuted;
    }

    public void SwitchSource()
    {
        switch (currentSource)
        {
            case Source.Channel:
                currentChannel = device1;
                currentSource = Source.Device1;
                break;
            case Source.Device1:
                currentChannel = device2;
                currentSource = Source.Device2;
                break;
            case Source.Device2:
                currentChannel = device3;
                currentSource = Source.Device3;
                break;
            case Source.Device3:
                currentChannel = channel.ToString();
                currentSource = Source.Channel;
                break;

        }
    }
}
