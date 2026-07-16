export class Link {
    public rel: string;
    public href: string;
    public method: string;

    constructor (
        rel: string,
        href: string,
        method: string
    ) {
        this.rel = rel;
        this.href = href;
        this.method = method;
    }
}