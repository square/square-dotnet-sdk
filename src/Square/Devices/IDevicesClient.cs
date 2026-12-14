using Square;
using Square.Core;
using Square.Devices.Codes;

namespace Square.Devices;

public partial interface IDevicesClient
{
    public CodesClient Codes { get; }

    /// <summary>
    /// Lists POS devices associated with the merchant. With Square API version
    /// 2026-12-16 or later, results include Android, iOS, Square Register, Square Terminal,
    /// Square Handheld, Kiosk, and Solo Station devices, regardless of the running application.
    /// Peripheral devices are excluded. A location filter matches a host's active application
    /// session location, so hosts without a matching active application session are omitted from
    /// location-filtered results. Earlier API versions return only Square Terminal
    /// and Square Handheld devices running Terminal API.
    /// </summary>
    Task<Pager<Device>> ListAsync(
        ListDevicesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieves Device with the associated `device_id`.
    /// </summary>
    Task<GetDeviceResponse> GetAsync(
        GetDevicesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
