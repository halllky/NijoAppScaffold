

namespace MyApp;

partial class OverridedApplicationService {

    protected override Task<ログインユーザー情報EditDto?> OnExecuteログイン状態確認Async(MessageSetter messages, OperationContext context) {

        if (LoginUser == null) {
            messages.AddError(MSG.NotLoggedInError());
            return Task.FromResult<ログインユーザー情報EditDto?>(null);
        }

        return Task.FromResult<ログインユーザー情報EditDto?>(LoginUser.ToEditDto());
    }
}
