namespace exam_system.Shared.RequestResponseResult;

public interface IRequestResponse<TSelf>
    where TSelf : RequestResponse, IRequestResponse<TSelf>
{
    static abstract TSelf Fail(params Error[] errors);
}
