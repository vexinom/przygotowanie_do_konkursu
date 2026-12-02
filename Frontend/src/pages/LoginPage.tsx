import LoginForm from "../components/LoginForm"
import avatarImg from "../assets/avatar_icon.png";

export default function LoginPage()
{
    return (<>
        <div className="absolute -top-12 left-1/2 h-24 w-24 -translate-x-1/2 overflow-hidden rounded-full border border-white/40 bg-[#2b2727]">
            <img
                src={avatarImg}
                alt=""
                className="h-full w-full object-cover"
            />
        </div>
        <LoginForm/>
    </>);
}