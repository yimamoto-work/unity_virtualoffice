using Unity.Netcode.Components;

/// <summary>
/// Workshop-only client-authoritative movement. NOT secure against cheating.
/// Never use avatar coordinates for access control or sensitive decisions.
/// </summary>
public sealed class OfficeOwnerNetworkTransform : NetworkTransform
{
    protected override bool OnIsServerAuthoritative() => false;
}
