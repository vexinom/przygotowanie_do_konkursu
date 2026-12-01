import type { ComponentType, SVGProps } from "react";

type IconProps = SVGProps<SVGSVGElement>;

function GitHubIcon(props: IconProps) {
  return (
    <svg viewBox="0 0 24 24" fill="currentColor" aria-hidden="true" {...props}>
      <path d="M12 .297c-6.63 0-12 5.373-12 12 0 5.303 3.438 9.8 8.205 11.385.6.113.82-.258.82-.577 0-.285-.01-1.04-.015-2.04-3.338.724-4.042-1.61-4.042-1.61C4.422 18.07 3.633 17.7 3.633 17.7c-1.087-.744.084-.729.084-.729 1.205.084 1.838 1.236 1.838 1.236 1.07 1.835 2.809 1.305 3.495.998.108-.776.417-1.305.76-1.605-2.665-.3-5.466-1.332-5.466-5.93 0-1.31.465-2.38 1.235-3.22-.135-.303-.54-1.523.105-3.176 0 0 1.005-.322 3.3 1.23.96-.267 1.98-.399 3-.405 1.02.006 2.04.138 3 .405 2.28-1.552 3.285-1.23 3.285-1.23.645 1.653.24 2.873.12 3.176.765.84 1.23 1.91 1.23 3.22 0 4.61-2.805 5.625-5.475 5.92.42.36.81 1.096.81 2.22 0 1.606-.015 2.896-.015 3.286 0 .315.21.69.825.57C20.565 22.092 24 17.592 24 12.297c0-6.627-5.373-12-12-12" />
    </svg>
  );
}

interface SocialLink {
  label: string;
  handle: string;
  href: string;
  Icon: ComponentType<IconProps>;
}

const SOCIAL_LINKS: SocialLink[] = [
  {
    label: "GitHub",
    handle: "MathScroll",
    href: "https://github.com/vexinom/przygotowanie_do_konkursu/",
    Icon: GitHubIcon,
  },
  {
    label: "Readme",
    handle: "README.md",
    href: "https://github.com/vexinom/przygotowanie_do_konkursu/blob/dev/README.md",
    Icon: GitHubIcon,
  },
  {
    label: "Frontend Docs",
    handle: "README.md",
    href: "https://github.com/vexinom/przygotowanie_do_konkursu/blob/dev/Frontend/README.md",
    Icon: GitHubIcon,
  },
  {
    label: "Backend Docs",
    handle: "README.md",
    href: "#",
    Icon: GitHubIcon,
  },
];

export default function Sidebar() {
  return (
    <aside className="mx-4 mt-4 mb-4 grid w-64 grid-rows-[1fr_auto_1fr] rounded-2xl bg-side-nav p-4 text-white">
      {/* row 1: logo, pinned to the top */}
      <div className="mb-4 flex h-24 w-full items-center justify-center gap-3 self-start rounded-2xl bg-black px-4">
        {/* Logo placeholder – replace with <img src="..." alt="MathScroll" /> */}
        <div
          aria-hidden="true"
          className="flex h-14 w-14 shrink-0 items-center justify-center rounded-xl border border-dashed border-white/40 text-xs text-white/50"
        >
          Logo
        </div>
        <span className="text-2xl font-bold">MathScroll</span>
      </div>

      {/* row 2: links, centered on the whole sidebar */}
      <nav aria-label="Media społecznościowe" className="flex flex-col gap-4 px-2">
        {SOCIAL_LINKS.map(({ label, handle, href, Icon }: SocialLink) => (
          <section key={label}>
            <h3 className="flex items-center gap-2 text-lg font-semibold">
              <Icon className="h-5 w-5 shrink-0" />
              {label}
            </h3>
            <a
              href={href}
              target="_blank"
              rel="noopener noreferrer"
              className="mt-1 ml-7 block w-fit rounded px-2 py-1 text-base font-normal text-white/70 hover:bg-nav-button-hover hover:text-white"
            >
              {handle}
            </a>
          </section>
        ))}
      </nav>


      {/* row 3: empty spacer that balances row 1 */}
      <div />
    </aside>
  );
}