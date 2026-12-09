namespace Mash.GUI.MNXArchiver.Icons;

public static class FileTypeIcons {
    private static readonly Dictionary<string, string> Extensions = CreateExtensions();
    private static readonly HashSet<string> BuildNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
        "MAKEFILE", "GNUMAKEFILE", "DOCKERFILE", "CONTAINERFILE", "VAGRANTFILE", "JENKINSFILE",
        "FASTFILE", "APPFILE", "MATCHFILE", "PODFILE", "CARTFILE", "GEMFILE", "RAKEFILE",
        "GUARDFILE", "CAPFILE", "BREWFILE", "BERKSFILE", "PROCFILE", "JUSTFILE", "TASKFILE", "BUILD", "WORKSPACE"
        };
    private static readonly HashSet<string> TextNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
        "README", "LICENSE", "LICENCE", "COPYING", "NOTICE", "AUTHORS", "CONTRIBUTORS", "CONTRIBUTING",
        "CHANGELOG", "CHANGES", "INSTALL", "NEWS", "TODO", "THANKS", "SECURITY", "CODEOWNERS", "MANIFEST"
        };

    /// <summary>Index metadata only. Even ambiguous names never trigger archive payload reads.</summary>
    public static string Classify(string name, bool isDirectory, bool videoSupported) {
        if (isDirectory) {
            return "folder";
            }
        if (name.Equals("CMakeLists.txt", StringComparison.OrdinalIgnoreCase)) {
            return "source-compiled";
            }
        if (BuildNames.Contains(name)) {
            return "source-script";
            }
        if (TextNames.Contains(name)) {
            return "text-plain";
            }
        if (IsVersionedLibrary(name)) {
            return "library-linux";
            }
        string extension = Path.GetExtension(name);
        if (Extensions.TryGetValue(extension, out string? category)) {
            if (category == "video") {
                return videoSupported ? "video-supported" : "video-unsupported";
                }
            return category;
            }
        return "file";
        }

    private static bool IsVersionedLibrary(string name) {
        int marker = name.LastIndexOf(".so.", StringComparison.OrdinalIgnoreCase);
        if (marker < 0 || marker + 4 == name.Length) {
            return false;
            }
        bool hasDigit = false;
        for (int index = marker + 4; index < name.Length; index++) {
            char character = name[index];
            if (char.IsAsciiDigit(character)) {
                hasDigit = true;
                }
            else if (character != '.') {
                return false;
                }
            }
        return hasDigit;
        }

    private static Dictionary<string, string> CreateExtensions() {
        Dictionary<string, string> extensions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        // Earlier groups win collisions. Keep the rules explicit instead of
        // guessing from file contents, which would turn NAS browsing into I/O.
        Add(extensions, "adobe-pdf", "pdf");
        Add(extensions, "adobe-psd", "psd psb");
        Add(extensions, "adobe-other", "ai aeps aep aepx prproj indd idml xdw fla swf");
        Add(extensions, "package-deb", "deb udeb");
        Add(extensions, "package-rpm", "rpm srpm");
        Add(extensions, "package-msi", "msi msp mst msix msixbundle");
        Add(extensions, "package-appimage", "appimage");
        Add(extensions, "package-other", "apk apks apkm aab xapk flatpak flatpakref flatpakrepo snap pkg pkgx nupkg snupkg whl gem ebuild ipk opk");
        Add(extensions, "archive-mnx", "mnx mn");
        Add(extensions, "archive-zip", "zip zipx jar war ear cbz");
        Add(extensions, "archive-rar", "rar cbr rev");
        Add(extensions, "archive-cab", "cab");
        Add(extensions, "archive-other", "7z tar gz tgz bz2 tbz tbz2 xz txz zst tzst lz lz4 lzma z arj ace arc pak rpa xna xao cpio xar sit sitx lha lzh zoo wim esd swm");
        Add(extensions, "file-binary", "bin raw vcd");
        Add(extensions, "disk-optical", "iso img cue toc udf cdr isz cso zso dax ciso wia rvz chd gcm wbfs wud wux");
        Add(extensions, "disk-proprietary", "ccd mds mdf nrg cif c2d gi bwt bwi bws b5t b5i b6t b6i cdi uif daa pdi p01 fcd lcd gcd ibp ibq");
        Add(extensions, "disk-apple", "dmg sparseimage sparsebundle smi ndif dc42");
        Add(extensions, "disk-virtual", "vhd vhdx vmdk vdi qcow qcow2 qed hdd hds ova ovf avhd avhdx vpx");
        Add(extensions, "disk-retro", "ima imz flp vfd dsk adf adz dms ipf st stx msa dim fdi hdi nhd d88 d64 d71 d81 g64 t64 tap tzx cas atr xfd pro atx scp kryo hfe");
        Add(extensions, "disk-filesystem", "squashfs sqfs cramfs romfs ext2 ext3 ext4 btrfs xfs jffs2 ubifs yaffs yaffs2 dd");
        Add(extensions, "library-linux", "so a la dylib");
        Add(extensions, "library-windows", "dll lib ocx tlb winmd");
        Add(extensions, "executable-linux", "elf run");
        Add(extensions, "executable-windows", "exe com scr cpl");
        Add(extensions, "executable-mac", "app command");
        Add(extensions, "source-dotnet", "cs csx vb fs fsx fsi fsproj csproj vbproj sln slnx java jav kt kts ktm scala sc clj cljs cljc edn");
        Add(extensions, "source-web-style", "css scss sass less styl stylus");
        Add(extensions, "source-web-markup", "html htm xhtml xht shtml shtm xml xsd xsl xslt dtd svg rss atom pug jade hbs handlebars mustache ejs njx nunjucks twig blade liquid vue svelte astro razor cshtml vbhtml asp aspx ascx ashx asmx jsp jspx cfm cfc ui glade");
        // .ts/.mts are TypeScript by default; .m2ts remains transport-stream video.
        Add(extensions, "source-web-script", "js mjs cjs jsx ts mts cts tsx jscript jse coffee litcoffee dart php php3 php4 php5 php7 php8 phtml phps cgi fcgi wasm wat");
        Add(extensions, "text-markup", "md markdown mdown mkd mkdn mdwn mdtxt mdtext mdx rmd qmd rst rest restructuredtext adoc asciidoc org textile creole wiki mediawiki mw pod rd rdoc texi texinfo tex latex ltx bib lyx nfo diz info chm hlp hxs hxi hxq hxr hxw help man roff troff groff nr tr ms mdoc 1 2 3 4 5 6 7 8 9 0p 1p 3p 3pm 3ssl 3x n l");
        Add(extensions, "source-compiled", "c h cc cpp cxx c++ hh hpp hxx h++ ino pde m mm rs go mod sum zig v vala vapi d di nim nims cr pas pp inc dpr dpk dfm ada adb ads f for f77 f90 f95 f03 f08 cobol cob cbl asm s a51 nasm masm swift objc hs lhs ml mli ex exs erl hrl elm re rei res resi jl matlab mat sci sce racket rkt scm ss lisp lsp cl el gd gdscript sqf pwn pawn glsl hlsl cg cginc shader frag vert comp geom tesc tese wgsl metal cu cuh vhd vhdl sv svh mk mak cmake gradle sbt ninja bazel bzl");
        Add(extensions, "file-config", "json jsonc json5 yaml yml toml ini conf config cfg properties desktop service socket timer target env editorconfig gitignore gitattributes");
        Add(extensions, "source-script", "sh bash zsh fish ksh csh tcsh ash dash ps1 psm1 psd1 ps1xml bat cmd btm vbs vbe wsf wsh hta au3 ahk applescript scpt osa tcl tk expect awk gawk mawk sed py pyw pyi pyx pxd pxi ipynb rb rbw erb rake gemspec pl pm plx t r rmd lua luac groovy gvy gy gsh rpy sql plsql tsql psql pgsql hql cql gql graphql proto thrift avsc idl");
        Add(extensions, "text-plain", "txt text readme read 1st me now inf asc ans log err out note notes todo msg sub faq howto guide hints tips news history changes changelog release relnotes whatsnew install setup build contributing authors credits thanks copying license licence notice patents legal eula tos privacy security codeowners manifest");
        Add(extensions, "text-office", "rtf doc docx docm dot dotx odt ott fodt sxw stw wpd wps wri pages abw zabw epub mobi azw azw3 fb2 djvu djv xps oxps xls xlsx xlsm xlt xltx ods ots csv tsv numbers ppt pptx pptm pps ppsx odp otp key");
        Add(extensions, "image-animated", "gif apng mng ani");
        Add(extensions, "image-static", "png jpg jpeg jpe jfif webp avif heic heif bmp dib tif tiff tga ico cur pcx ppm pgm pbm pnm pam qoi exr hdr dds ktx ktx2 kra ora xcf arw cr2 cr3 nef nrw orf raf rw2 dng eps ps");
        Add(extensions, "audio-lossy", "mp3 mp2 mpa aac m4a ogg oga opus wma amr 3ga ac3 eac3 dts ra ram aiffc");
        Add(extensions, "audio-lossless", "flac wav wave aif aiff alac ape wv tak tta pcm dsf dff caf");
        Add(extensions, "video-dvd", "vob ifo bup");
        Add(extensions, "video", "mp4 m4v mkv avi mov qt webm wmv asf flv f4v mpeg mpg mpe m1v m2v m2ts mts ts mxf ogv ogm 3gp 3g2 rm rmvb dv y4m");
        return extensions;
        }

    private static void Add(Dictionary<string, string> extensions, string icon, string values) {
        foreach (string extension in values.Split(' ', StringSplitOptions.RemoveEmptyEntries)) {
            extensions.TryAdd("." + extension, icon);
            }
        }
    }
